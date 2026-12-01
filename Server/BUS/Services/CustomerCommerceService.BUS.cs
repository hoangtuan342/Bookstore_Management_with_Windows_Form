using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class CustomerCommerceService
    {
        private readonly CartDao _cartDao;
        private readonly CustomerDao _customerDao;
        private readonly BookDao _bookDao;
        private readonly OrderDao _orderDao;
        private readonly PromotionDao _promotionDao;
        private readonly BookPricingService pricing;

        public CustomerCommerceService() : this(new CartDao(), new CustomerDao(), new BookDao(), new OrderDao(), new PromotionDao(), new BookPricingService()) { }

        public CustomerCommerceService(CartDao cartDao, CustomerDao customerDao, BookDao bookDao, OrderDao orderDao, PromotionDao promotionDao, BookPricingService pricing)
        {
            _cartDao = cartDao;
            _customerDao = customerDao;
            _bookDao = bookDao;
            _orderDao = orderDao;
            _promotionDao = promotionDao;
            this.pricing = pricing;
        }

        public CustomerCommerceService(BookStoreDao dao, BookPricingService pricing)
            : this(dao.Carts, dao.Customers, dao.Books, dao.Orders, dao.Promotions, pricing) { }

        public List<StoreCartLineDto> GetCart(string customerId)
        {
            var cart = _cartDao.GetCustomerCart(customerId);
            var bookIds = new List<string>();
            foreach (var item in cart) bookIds.Add(item.BookId);

            var discounts = pricing.GetActiveDiscounts(bookIds, DateTime.UtcNow);
            var result = new List<StoreCartLineDto>();
            foreach (var item in cart)
            {
                decimal discount = discounts.ContainsKey(item.BookId) ? discounts[item.BookId] : 0;
                decimal unitPrice = BookPricingService.ApplyDiscount(item.SalePrice, discount);
                result.Add(new StoreCartLineDto(
                    item.BookId, item.Title, item.Author, unitPrice,
                    item.Quantity, item.AvailableStock, unitPrice * item.Quantity, item.CoverImagePath));
            }
            return result;
        }

        public void SetCartQuantity(string customerId, string bookId, int quantity)
        {
            var book = _bookDao.GetBookForCart(bookId);
            if (book == null)
            {
                throw new KeyNotFoundException("Không tìm thấy sách.");
            }
            if (quantity < 1 || quantity > 99)
            {
                throw new ArgumentException("Số lượng phải từ 1 đến 99.");
            }
            if (quantity > book.Value.Stock)
            {
                throw new InvalidOperationException("Số lượng vượt quá tồn kho hiện tại.");
            }

            _customerDao.EnsureCustomerRecord(customerId, "Khách vãng lai", null, null);
            _cartDao.SetCartItem(customerId, bookId, quantity);
        }

        public void RemoveCartItem(string customerId, string bookId)
        {
            _cartDao.RemoveCartItem(customerId, bookId);
        }

        public List<StoreOrderDto> GetOrders(string customerId)
        {
            return _orderDao.GetCustomerOrders(customerId);
        }

        public StoreOrderDto? GetOrder(string orderId, string customerId)
        {
            return _orderDao.FindCustomerOrder(orderId, customerId);
        }

        public StoreOrderDto Checkout(string customerId, CheckoutDetailsDto command)
        {
            var payment = command.PaymentMethod.Trim();
            if (payment != "CashOnDelivery" && payment != "BankTransfer")
            {
                throw new ArgumentException("Phương thức thanh toán hiện hỗ trợ COD hoặc chuyển khoản mô phỏng.");
            }
            if (command.ShippingAddress.Trim().Length < 8 || command.ShippingAddress.Trim().Length > 500)
            {
                throw new ArgumentException("Địa chỉ giao hàng phải từ 8 đến 500 ký tự.");
            }
            if (!new PhoneAttribute().IsValid(command.ReceiverPhone) || command.ReceiverPhone.Length > 30)
            {
                throw new ArgumentException("Số điện thoại người nhận không hợp lệ.");
            }
            if (command.VoucherCode != null && command.VoucherCode.Length > 40)
            {
                throw new ArgumentException("Mã voucher không được vượt quá 40 ký tự.");
            }

            // Đảm bảo mã khách hàng đã tồn tại trong bảng KH (hỗ trợ cả khách vãng lai/guest)
            var customerName = !string.IsNullOrWhiteSpace(command.ReceiverName) ? command.ReceiverName.Trim() : "Khách vãng lai";
            _customerDao.EnsureCustomerRecord(customerId, customerName, command.ReceiverPhone.Trim(), command.ShippingAddress.Trim());

            bool isDirectBuy = !string.IsNullOrWhiteSpace(command.DirectBookId);
            List<(string BookId, string Title, string Author, decimal SalePrice, int AvailableStock, int Quantity, string? CoverImagePath)> checkoutItems;

            if (isDirectBuy)
            {
                var book = _bookDao.GetBookForDirectBuy(command.DirectBookId!.Trim());
                if (book == null)
                {
                    throw new KeyNotFoundException("Không tìm thấy sản phẩm cần mua.");
                }
                int qty = Math.Clamp(command.DirectQuantity ?? 1, 1, 99);
                if (book.Value.Stock < qty)
                {
                    throw new InvalidOperationException($"Sách '{book.Value.Title}' không đủ tồn kho (còn {book.Value.Stock}).");
                }
                checkoutItems = [(book.Value.BookId, book.Value.Title, book.Value.Author, book.Value.Price, book.Value.Stock, qty, book.Value.CoverImagePath)];
            }
            else
            {
                checkoutItems = _cartDao.GetCustomerCart(customerId);
                if (checkoutItems.Count == 0)
                {
                    throw new InvalidOperationException("Giỏ hàng đang trống.");
                }

                var unavailable = checkoutItems.FirstOrDefault(x => x.AvailableStock < x.Quantity);
                if (unavailable.BookId != null)
                {
                    throw new InvalidOperationException($"Sách '{unavailable.Title}' không đủ tồn kho (còn {unavailable.AvailableStock}).");
                }
            }

            var now = DateTime.UtcNow;
            var bookIds = new List<string>();
            foreach (var item in checkoutItems) bookIds.Add(item.BookId);

            var promoDetails = pricing.GetActivePromotionDetails(bookIds, now);

            var lines = new List<(string BookId, int Quantity, decimal UnitPrice, decimal LineTotal)>();
            var storeLines = new List<StoreOrderLineDto>();
            var itemPromoNames = new List<string>();
            decimal subtotal = 0m;
            decimal itemDiscount = 0m;

            foreach (var item in checkoutItems)
            {
                decimal discountPct = 0m;
                string promoName = string.Empty;
                if (promoDetails.TryGetValue(item.BookId, out var pInfo))
                {
                    discountPct = pInfo.DiscountPercent;
                    promoName = pInfo.PromoName;
                    if (discountPct > 0 && !string.IsNullOrWhiteSpace(promoName) && !itemPromoNames.Contains(promoName))
                    {
                        itemPromoNames.Add(promoName);
                    }
                }

                decimal unitPrice = BookPricingService.ApplyDiscount(item.SalePrice, discountPct);
                decimal lineTotal = unitPrice * item.Quantity;

                subtotal += lineTotal;
                itemDiscount += (item.SalePrice - unitPrice) * item.Quantity;

                lines.Add((item.BookId, item.Quantity, unitPrice, lineTotal));
                storeLines.Add(new StoreOrderLineDto(
                    item.BookId, item.Title, item.Quantity, unitPrice, lineTotal, item.CoverImagePath,
                    originalPrice: item.SalePrice, discountPercent: discountPct, promotionName: promoName));
            }

            var (orderRate, orderPromoName, orderMinAmount) = pricing.GetOrderDiscountDetails(subtotal, now);

            decimal voucherRate = 0;
            string voucherPromoName = "";
            string? voucherCode = command.VoucherCode?.Trim();
            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                var v = _promotionDao.FindVoucher(voucherCode);
                if (v == null || v.Status != "Active" || (v.ExpiresAt.HasValue && v.ExpiresAt.Value < now)
                    || (v.MaxUsageCount.HasValue && v.UsageCount >= v.MaxUsageCount.Value))
                {
                    throw new InvalidOperationException("Voucher không tồn tại, đã hết hạn hoặc đã hết lượt sử dụng.");
                }
                var vDetails = pricing.GetVoucherDiscountDetails(voucherCode, now);
                voucherRate = vDetails.DiscountPercent;
                voucherPromoName = vDetails.PromoName;
                if (voucherRate <= 0)
                {
                    throw new InvalidOperationException("Voucher hiện không áp dụng được.");
                }
            }

            var appliedRate = Math.Max(orderRate, voucherRate);
            var orderDiscount = decimal.Round(subtotal * appliedRate / 100m, 2, MidpointRounding.AwayFromZero);

            // Tổng hợp mô tả khuyến mãi
            var discountDescriptions = new List<string>();
            if (itemPromoNames.Count > 0)
            {
                discountDescriptions.Add($"Giảm theo sách: {string.Join(", ", itemPromoNames)} (-{itemDiscount:N0} ₫)");
            }

            if (voucherRate >= orderRate && voucherRate > 0)
            {
                var vPromo = !string.IsNullOrWhiteSpace(voucherPromoName) ? $" ({voucherPromoName})" : "";
                discountDescriptions.Add($"Voucher {voucherCode}: giảm {voucherRate:0.#}% (-{orderDiscount:N0} ₫){vPromo}");
            }
            else if (orderRate > 0)
            {
                var oPromo = !string.IsNullOrWhiteSpace(orderPromoName) ? $" ({orderPromoName})" : "";
                var minStr = orderMinAmount > 0 ? $"cho đơn từ {orderMinAmount:N0} ₫" : "đơn hàng";
                discountDescriptions.Add($"Giảm {orderRate:0.#}% {minStr} (-{orderDiscount:N0} ₫){oPromo}");
            }

            var discountDescription = string.Join("; ", discountDescriptions);

            string? finalVoucherId = (voucherRate >= orderRate && voucherRate > 0) ? voucherCode : null;
            var orderId = $"HD{now:yyyyMMddHHmmss}{Convert.ToHexString(RandomNumberGenerator.GetBytes(3))}";
            var totalAmount = subtotal - orderDiscount;
            var totalDiscount = itemDiscount + orderDiscount;
            var payStatus = payment == "CashOnDelivery" ? "Unpaid" : "AwaitingPayment";

            _orderDao.InsertOrder(orderId, now, customerId, null, finalVoucherId,
                totalAmount, totalDiscount, "Pending", payStatus, payment,
                command.ShippingAddress.Trim(), command.ReceiverPhone.Trim(), lines, discountDescription);

            if (!isDirectBuy)
            {
                _cartDao.ClearCart(customerId);
            }

            var orderDto = new StoreOrderDto(
                orderId, now, "Pending", payStatus, payment,
                command.ShippingAddress.Trim(), command.ReceiverPhone.Trim(),
                totalAmount, totalDiscount, storeLines, discountDescription, finalVoucherId);

            return orderDto;
        }

        public void CancelOrder(string id, string customerId)
        {
            var order = _orderDao.FindCustomerOrder(id, customerId);
            if (order == null)
            {
                throw new KeyNotFoundException("Không tìm thấy đơn hàng.");
            }
            if (order.Status != "Pending" && order.Status != "Confirmed")
            {
                throw new InvalidOperationException("Chỉ có thể hủy đơn đang chờ xác nhận hoặc đã xác nhận, trước khi bắt đầu giao.");
            }

            _orderDao.RestoreStock(id);
            _orderDao.DecrementVoucherUsage(id);

            var newPayStatus = order.PaymentStatus == "Paid" ? "RefundPending" : "Cancelled";
            _orderDao.UpdateOrderStatus(id, "Cancelled", newPayStatus);
        }
    }
}
