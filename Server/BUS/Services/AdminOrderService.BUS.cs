using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminOrderService
    {
        private readonly OrderDao _orderDao;
        private readonly BookDao _bookDao;
        private readonly CustomerDao _customerDao;
        private readonly EmployeeDao _employeeDao;
        private readonly BookPricingService _pricing;

        // Danh sách đơn hàng được load vào RAM
        private List<ManagerOrderRowDto> _orders = new();

        public AdminOrderService() : this(new OrderDao(), new BookDao(), new CustomerDao(), new EmployeeDao(), new BookPricingService()) { }

        public AdminOrderService(OrderDao orderDao, BookDao bookDao, CustomerDao customerDao, EmployeeDao employeeDao, BookPricingService pricing)
        {
            _orderDao = orderDao;
            _bookDao = bookDao;
            _customerDao = customerDao;
            _employeeDao = employeeDao;
            _pricing = pricing;
        }

        public AdminOrderService(OrderDao orderDao, BookPricingService pricing) : this(orderDao, new BookDao(), new CustomerDao(), new EmployeeDao(), pricing) { }

        public AdminOrderService(BookStoreDao dao, BookPricingService pricing) : this(dao.Orders, dao.Books, dao.Customers, dao.Employees, pricing) { }

        // ---- READ ----
        public List<ManagerOrderRowDto> GetOrders() => _orders;

        // ----------------------------------------------------------------
        // Synchronous Methods (Phong cách thiết kế 3 lớp truyền thống)
        // ----------------------------------------------------------------
        public List<ManagerOrderRowDto> GetOrdersList(string? status = null)
        {
            if (_orders.Count == 0) _orders = _orderDao.GetAllOrders();
            if (string.IsNullOrWhiteSpace(status)) return _orders;
            return _orders.Where(x => x.OrderStatus == status).ToList();
        }

        public List<ManagerOrderLineDto> GetLines(string orderId)
            => _orderDao.GetOrderLines(orderId);

        public AdminOrderCreated Create(CreateAdminOrderDto command, int? accountId)
        {
            var payment = command.PaymentMethod.Trim();
            if (payment != "CashOnDelivery" && payment != "BankTransfer")
                throw new ArgumentException("Phương thức thanh toán không hợp lệ.");

            if (string.IsNullOrWhiteSpace(command.CustomerId))
                throw new ArgumentException("Vui lòng chọn khách hàng.");

            if (command.ShippingAddress.Trim().Length < 8 || command.ShippingAddress.Trim().Length > 500)
                throw new ArgumentException("Địa chỉ giao hàng phải từ 8 đến 500 ký tự.");

            if (command.ReceiverPhone.Length > 30 || !new System.ComponentModel.DataAnnotations.PhoneAttribute().IsValid(command.ReceiverPhone))
                throw new ArgumentException("Số điện thoại người nhận không hợp lệ.");

            ValidateOrderLines(command.Lines);

            var bookIds = GetBookIds(command.Lines);
            var books = _bookDao.GetBooksForOrder(bookIds);
            if (books.Count != command.Lines.Count)
                throw new ArgumentException("Một hoặc nhiều đầu sách không tồn tại hoặc đang ẩn.");

            // Kiểm tra tồn kho từng sách
            foreach (var line in command.Lines)
            {
                var book = FindBook(books, line.BookId);
                if (string.IsNullOrEmpty(book.BookId) || book.Stock < line.Quantity)
                    throw new InvalidOperationException($"Tồn kho '{line.BookId}' không đủ.");
            }

            var now = DateTime.UtcNow;
            var pricingResult = CalculateOrderPricing(command.Lines, books, now);

            var orderId = $"HD{now:yyyyMMddHHmmss}{Convert.ToHexString(RandomNumberGenerator.GetBytes(3))}";
            var payStatus = payment == "CashOnDelivery" ? "Unpaid" : "AwaitingPayment";
            var employeeId = !string.IsNullOrWhiteSpace(command.EmployeeId) ? command.EmployeeId : null;

            // Xác định hoặc tự tạo hồ sơ khách hàng
            var (customerId, customerName) = ResolveOrCreateCustomer(command);

            _orderDao.InsertOrder(
                orderId, now, customerId, employeeId, null,
                pricingResult.TotalAmount, pricingResult.TotalDiscount,
                "Pending", payStatus, payment,
                command.ShippingAddress.Trim(), command.ReceiverPhone.Trim(),
                pricingResult.DaoLines,
                pricingResult.DiscountDescription);

            var employeeName = GetEmployeeNameById(employeeId);

            var newRow = new ManagerOrderRowDto(
                orderId, now, "Pending", payStatus, payment, pricingResult.TotalAmount,
                customerName, employeeName, command.ReceiverPhone, command.ShippingAddress,
                pricingResult.TotalQuantity,
                pricingResult.DtoLines,
                discountAmount: pricingResult.TotalDiscount,
                discountDescription: pricingResult.DiscountDescription);

            _orders.Insert(0, newRow);
            return new AdminOrderCreated(orderId, pricingResult.TotalAmount, now);
        }

        public void Update(string id, UpdateAdminOrderDto command)
        {
            if (_orders.Count == 0) GetOrdersList();
            var cached = FindOrderById(id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy đơn hàng.");

            var payment = command.PaymentMethod?.Trim() ?? cached.PaymentMethod;
            var paymentStatus = command.PaymentStatus?.Trim() ?? cached.PaymentStatus;

            // Nếu người dùng có cập nhật danh sách mặt hàng (Lines)
            if (command.Lines != null && command.Lines.Count > 0)
            {
                if (cached.OrderStatus == "Completed" || cached.OrderStatus == "Cancelled")
                    throw new InvalidOperationException("Không thể sửa mặt hàng của đơn đã hoàn thành hoặc đã hủy.");

                ValidateOrderLines(command.Lines);

                var bookIds = GetBookIds(command.Lines);
                var books = _bookDao.GetBooksForOrder(bookIds);
                if (books.Count != command.Lines.Count)
                    throw new ArgumentException("Một hoặc nhiều đầu sách không tồn tại hoặc đang ẩn.");

                var now = DateTime.UtcNow;
                var pricingResult = CalculateOrderPricing(command.Lines, books, now);

                _orderDao.UpdateOrderFull(
                    id, command.ShippingAddress.Trim(), command.ReceiverPhone.Trim(),
                    payment, paymentStatus,
                    pricingResult.TotalAmount, pricingResult.TotalDiscount,
                    pricingResult.DaoLines, command.EmployeeId, pricingResult.DiscountDescription);

                cached.ShippingAddress = command.ShippingAddress;
                cached.ReceiverPhone = command.ReceiverPhone;
                cached.PaymentMethod = payment;
                cached.PaymentStatus = paymentStatus;
                if (!string.IsNullOrWhiteSpace(command.EmployeeId))
                {
                    var empName = GetEmployeeNameById(command.EmployeeId);
                    if (!string.IsNullOrEmpty(empName)) cached.EmployeeName = empName;
                }
                if (!string.IsNullOrWhiteSpace(command.CustomerName)) cached.CustomerName = command.CustomerName;
                cached.TotalAmount = pricingResult.TotalAmount;
                cached.DiscountAmount = pricingResult.TotalDiscount;
                cached.DiscountDescription = pricingResult.DiscountDescription;
                cached.ItemCount = pricingResult.TotalQuantity;
                cached.Lines = pricingResult.DtoLines;
            }
            else
            {
                _orderDao.UpdateOrderInfo(id, command.ShippingAddress.Trim(), command.ReceiverPhone.Trim(), payment, command.EmployeeId);
                cached.ShippingAddress = command.ShippingAddress;
                cached.ReceiverPhone = command.ReceiverPhone;
                cached.PaymentMethod = payment;
                if (!string.IsNullOrWhiteSpace(command.EmployeeId))
                {
                    var empName = GetEmployeeNameById(command.EmployeeId);
                    if (!string.IsNullOrEmpty(empName)) cached.EmployeeName = empName;
                }
                if (!string.IsNullOrWhiteSpace(command.CustomerName)) cached.CustomerName = command.CustomerName;
                if (!string.IsNullOrWhiteSpace(command.PaymentStatus))
                {
                    cached.PaymentStatus = command.PaymentStatus;
                    _orderDao.UpdateOrderStatus(id, cached.OrderStatus, command.PaymentStatus);
                }
            }
        }

        public void UpdateStatus(string id, string status, int? accountId)
        {
            var next = status.Trim();
            if (next != "Confirmed" && next != "Shipping" && next != "Completed" && next != "Cancelled")
                throw new ArgumentException("Trạng thái đơn hàng không hợp lệ.");

            if (_orders.Count == 0) GetOrdersList();
            var cached = FindOrderById(id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy đơn hàng.");

            if (!IsStatusTransitionAllowed(cached.OrderStatus, next))
                throw new InvalidOperationException($"Không thể chuyển đơn từ {cached.OrderStatus} sang {next}.");

            string? newPayStatus = null;
            if (next == "Cancelled")
            {
                _orderDao.RestoreStock(id);
                _orderDao.DecrementVoucherUsage(id);
                newPayStatus = cached.PaymentStatus == "Paid" ? "RefundPending" : "Cancelled";
            }
            if (next == "Completed" && cached.PaymentMethod == "CashOnDelivery")
                newPayStatus = "Paid";

            _orderDao.UpdateOrderStatus(id, next, newPayStatus);

            cached.OrderStatus = next;
            if (newPayStatus != null) cached.PaymentStatus = newPayStatus;
        }

        public void MarkBankTransferPaid(string id)
        {
            if (_orders.Count == 0) GetOrdersList();
            var cached = FindOrderById(id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy đơn hàng.");
            if (cached.PaymentMethod != "BankTransfer" || cached.PaymentStatus != "AwaitingPayment")
                throw new InvalidOperationException("Đơn này không ở trạng thái chờ xác nhận chuyển khoản.");

            _orderDao.UpdateOrderStatus(id, cached.OrderStatus, "Paid");
            cached.PaymentStatus = "Paid";
        }

        public void MarkRefundCompleted(string id)
        {
            if (_orders.Count == 0) GetOrdersList();
            var cached = FindOrderById(id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy đơn hàng.");
            if (cached.OrderStatus != "Cancelled" || cached.PaymentStatus != "RefundPending")
                throw new InvalidOperationException("Đơn này không chờ ghi nhận hoàn tiền.");

            _orderDao.UpdateOrderStatus(id, "Cancelled", "Refunded");
            cached.PaymentStatus = "Refunded";
        }

        #region Các hàm hỗ trợ nội bộ (Tách nhỏ để dễ đọc và bảo trì)
        private ManagerOrderRowDto? FindOrderById(string id)
        {
            foreach (var order in _orders)
            {
                if (order.Id == id) return order;
            }
            return null;
        }

        private static bool IsStatusTransitionAllowed(string currentStatus, string nextStatus)
        {
            if (currentStatus == "Pending") return nextStatus == "Confirmed" || nextStatus == "Cancelled";
            if (currentStatus == "Confirmed") return nextStatus == "Shipping" || nextStatus == "Cancelled";
            if (currentStatus == "Shipping") return nextStatus == "Completed";
            return false;
        }

        private static void ValidateOrderLines(List<CreateAdminOrderLineDto> lines)
        {
            if (lines.Count < 1 || lines.Count > 1000)
                throw new ArgumentException("Đơn hàng cần có sách và số lượng hợp lệ.");

            var seenBookIds = new HashSet<string>();
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line.BookId) || line.Quantity < 1 || line.Quantity > 99)
                    throw new ArgumentException("Đơn hàng cần có sách và số lượng hợp lệ (1-99).");

                if (!seenBookIds.Add(line.BookId))
                    throw new ArgumentException("Mỗi đầu sách chỉ được xuất hiện một lần trong đơn.");
            }
        }

        private static string[] GetBookIds(List<CreateAdminOrderLineDto> lines)
        {
            var ids = new string[lines.Count];
            for (int i = 0; i < lines.Count; i++)
            {
                ids[i] = lines[i].BookId;
            }
            return ids;
        }

        private static (string BookId, string Title, decimal Price, int Stock) FindBook(
            List<(string BookId, string Title, decimal Price, int Stock)> books, string bookId)
        {
            foreach (var book in books)
            {
                if (book.BookId == bookId) return book;
            }
            return default;
        }

        private string GetEmployeeNameById(string? employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId)) return string.Empty;
            var employees = _employeeDao.GetAllEmployees();
            foreach (var emp in employees)
            {
                if (emp.Id == employeeId) return $"{emp.LastName} {emp.FirstName}".Trim();
            }
            return string.Empty;
        }

        private (string CustomerId, string CustomerName) ResolveOrCreateCustomer(CreateAdminOrderDto command)
        {
            var customerId = command.CustomerId;
            var customerName = !string.IsNullOrWhiteSpace(command.CustomerName) ? command.CustomerName.Trim() : command.CustomerId;

            var allCustomers = _customerDao.GetAllCustomers();
            foreach (var c in allCustomers)
            {
                if (c.Id.Equals(customerId, StringComparison.OrdinalIgnoreCase) ||
                    c.FullName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                {
                    return (c.Id, c.FullName);
                }
            }

            // Tự sinh mã khách hàng mới và lưu vào bảng KH
            var newCusId = $"KH{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}";
            try
            {
                _customerDao.InsertCustomer(new SaveCustomerDto
                {
                    Id = newCusId,
                    FullName = customerName,
                    PhoneNumber = command.ReceiverPhone?.Trim(),
                    Address = command.ShippingAddress?.Trim()
                }, null);
                return (newCusId, customerName);
            }
            catch
            {
                var fallbackId = allCustomers.Count > 0 ? allCustomers[0].Id : "KH00000001";
                return (fallbackId, customerName);
            }
        }

        private OrderPricingResult CalculateOrderPricing(
            List<CreateAdminOrderLineDto> requestLines,
            List<(string BookId, string Title, decimal Price, int Stock)> books,
            DateTime nowUtc)
        {
            var bookIdList = new List<string>();
            foreach (var l in requestLines) bookIdList.Add(l.BookId);

            var promoDetails = _pricing.GetActivePromotionDetails(bookIdList, nowUtc);
            var daoLines = new List<(string BookId, int Quantity, decimal UnitPrice, decimal LineTotal)>();
            var dtoLines = new List<ManagerOrderLineDto>();
            var itemPromoNames = new List<string>();

            decimal subtotal = 0m;
            decimal itemDiscount = 0m;
            int totalQuantity = 0;

            foreach (var req in requestLines)
            {
                var book = FindBook(books, req.BookId);
                decimal discPct = 0m;
                string promoName = string.Empty;

                if (promoDetails.TryGetValue(req.BookId, out var pInfo))
                {
                    discPct = pInfo.DiscountPercent;
                    promoName = pInfo.PromoName;
                    if (discPct > 0 && !string.IsNullOrWhiteSpace(promoName) && !itemPromoNames.Contains(promoName))
                    {
                        itemPromoNames.Add(promoName);
                    }
                }

                decimal unitPrice = BookPricingService.ApplyDiscount(book.Price, discPct);
                decimal lineTotal = unitPrice * req.Quantity;

                subtotal += lineTotal;
                itemDiscount += (book.Price - unitPrice) * req.Quantity;
                totalQuantity += req.Quantity;

                daoLines.Add((req.BookId, req.Quantity, unitPrice, lineTotal));
                dtoLines.Add(new ManagerOrderLineDto(
                    req.BookId, book.Title, req.Quantity, unitPrice, lineTotal,
                    originalPrice: book.Price, discountPercent: discPct, promotionName: promoName));
            }

            // Tính khuyến mãi theo tổng giá trị đơn hàng
            var (orderDiscPct, orderPromoName, orderMinAmount) = _pricing.GetOrderDiscountDetails(subtotal, nowUtc);
            decimal orderDiscount = decimal.Round(subtotal * orderDiscPct / 100m, 2, MidpointRounding.AwayFromZero);
            decimal totalAmount = subtotal - orderDiscount;
            decimal totalDiscount = itemDiscount + orderDiscount;

            var descParts = new List<string>();
            if (itemPromoNames.Count > 0)
            {
                descParts.Add($"Giảm theo sách: {string.Join(", ", itemPromoNames)} (-{itemDiscount:N0} ₫)");
            }
            if (orderDiscPct > 0)
            {
                var promoSuffix = !string.IsNullOrWhiteSpace(orderPromoName) ? $" ({orderPromoName})" : "";
                var minStr = orderMinAmount > 0 ? $"cho đơn từ {orderMinAmount:N0} ₫" : "đơn hàng";
                descParts.Add($"Giảm {orderDiscPct:0.#}% {minStr} (-{orderDiscount:N0} ₫){promoSuffix}");
            }

            return new OrderPricingResult
            {
                TotalAmount = totalAmount,
                TotalDiscount = totalDiscount,
                TotalQuantity = totalQuantity,
                DiscountDescription = string.Join("; ", descParts),
                DaoLines = daoLines,
                DtoLines = dtoLines
            };
        }

        private class OrderPricingResult
        {
            public decimal TotalAmount { get; set; }
            public decimal TotalDiscount { get; set; }
            public int TotalQuantity { get; set; }
            public string DiscountDescription { get; set; } = string.Empty;
            public List<(string BookId, int Quantity, decimal UnitPrice, decimal LineTotal)> DaoLines { get; set; } = new();
            public List<ManagerOrderLineDto> DtoLines { get; set; } = new();
        }
        #endregion

        /// <summary>
        /// Tìm kiếm nâng cao danh sách hóa đơn trên List trong RAM theo từ khóa, trạng thái và khoảng ngày lập.
        /// </summary>
        public static List<ManagerOrderRowDto> SearchOrdersAdvanced(
            List<ManagerOrderRowDto> source,
            string? keyword = null,
            string? orderStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var result = new List<ManagerOrderRowDto>();
            var kw = keyword?.Trim();

            foreach (var order in source)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    bool matched =
                        order.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        order.CustomerName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (order.EmployeeName?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        order.ReceiverPhone.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        order.OrderStatus.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        order.PaymentStatus.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        order.PaymentMethod.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        order.ShippingAddress.Contains(kw, StringComparison.OrdinalIgnoreCase);

                    if (!matched && order.Lines != null)
                    {
                        foreach (var line in order.Lines)
                        {
                            if (line.BookId.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                                line.Title.Contains(kw, StringComparison.OrdinalIgnoreCase))
                            {
                                matched = true;
                                break;
                            }
                        }
                    }

                    if (!matched) continue;
                }

                if (!string.IsNullOrWhiteSpace(orderStatus) &&
                    !string.Equals(order.OrderStatus, orderStatus, StringComparison.OrdinalIgnoreCase))
                    continue;

                var createdDate = order.CreatedAt.ToLocalTime().Date;
                if (fromDate.HasValue && createdDate < fromDate.Value.Date) continue;
                if (toDate.HasValue && createdDate > toDate.Value.Date) continue;

                result.Add(order);
            }

            return result;
        }
    }

    public class AdminOrderCreated
    {
        public string Id { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }

        public AdminOrderCreated() { }

        public AdminOrderCreated(string id, decimal totalAmount, DateTime createdAt)
        {
            Id = id;
            TotalAmount = totalAmount;
            CreatedAt = createdAt;
        }
    }
}
