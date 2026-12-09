using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrangSach.Customer.BUS;
using TrangSach.Shared.DTO;

namespace TrangSach.Customer.Web.Pages.Checkout;

public sealed class IndexModel(CustomerWebApiClient api) : CustomerPageModel
{
    [BindProperty] public CheckoutInput Input { get; set; } = new();
    public List<StoreCartLineDto> Lines { get; private set; } = [];
    public decimal Subtotal => Lines.Sum(line => line.LineTotal);
    public decimal OrderDiscountPercent { get; private set; }
    public string OrderPromoName { get; private set; } = string.Empty;
    public decimal OrderMinAmount { get; private set; }
    public decimal OrderDiscountAmount => decimal.Round(Subtotal * OrderDiscountPercent / 100m, 2, MidpointRounding.AwayFromZero);
    public decimal EstimatedTotal => Math.Max(0m, Subtotal - OrderDiscountAmount);
    public AccountProfileDto? CustomerProfile { get; private set; }
    public bool IsDirectBuy => !string.IsNullOrWhiteSpace(Input.DirectBookId);

    public async Task<IActionResult> OnGetAsync(string? bookId, int? quantity, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(bookId))
        {
            Input.DirectBookId = bookId.Trim();
            Input.DirectQuantity = Math.Max(1, quantity ?? 1);
        }

        await LoadAsync(ct);
        ViewData["Title"] = "Thanh toán";
        if (Lines.Count == 0)
        {
            TempData["Notice"] = IsDirectBuy ? "Sản phẩm mua ngay không tồn tại hoặc đã hết hàng." : "Giỏ hàng đang trống.";
            return RedirectToPage(IsDirectBuy ? "/Books/Index" : "/Cart/Index");
        }

        try
        {
            var token = await EnsureCustomerTokenAsync(api, ct);
            if (User.FindFirstValue("is_guest") != "true")
            {
                CustomerProfile = await api.GetProfileAsync(token, ct);
                if (CustomerProfile is not null)
                {
                    if (string.IsNullOrWhiteSpace(Input.ReceiverName) && !string.IsNullOrWhiteSpace(CustomerProfile.FullName))
                    {
                        Input.ReceiverName = CustomerProfile.FullName;
                    }
                    if (string.IsNullOrWhiteSpace(Input.ReceiverPhone) && !string.IsNullOrWhiteSpace(CustomerProfile.PhoneNumber))
                    {
                        Input.ReceiverPhone = CustomerProfile.PhoneNumber;
                    }
                    if (string.IsNullOrWhiteSpace(Input.ShippingAddress) && !string.IsNullOrWhiteSpace(CustomerProfile.Address))
                    {
                        Input.ShippingAddress = CustomerProfile.Address;
                    }
                }
            }
        }
        catch { }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Thanh toán";
        if (Input.PaymentMethod is not ("CashOnDelivery" or "BankTransfer"))
            ModelState.AddModelError("Input.PaymentMethod", "Chọn phương thức thanh toán hợp lệ.");
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }
        try
        {
            var token = await EnsureCustomerTokenAsync(api, ct);
            StoreOrderDto order;
            var checkoutDto = new CheckoutDetailsDto(
                Input.ShippingAddress.Trim(),
                Input.ReceiverPhone.Trim(),
                Input.PaymentMethod,
                string.IsNullOrWhiteSpace(Input.VoucherCode) ? null : Input.VoucherCode.Trim(),
                string.IsNullOrWhiteSpace(Input.ReceiverName) ? null : Input.ReceiverName.Trim(),
                string.IsNullOrWhiteSpace(Input.DirectBookId) ? null : Input.DirectBookId.Trim(),
                Input.DirectQuantity);

            try
            {
                order = await api.CheckoutAsync(token, checkoutDto, ct);
            }
            catch (Exception ex) when (CustomerWebApiClient.IsUnauthorizedException(ex))
            {
                token = await EnsureCustomerTokenAsync(api, ct, forceRefresh: true);
                order = await api.CheckoutAsync(token, checkoutDto, ct);
            }

            TempData["Notice"] = "Đặt hàng thành công.";
            return RedirectToPage("/Orders/Details", new { id = order.Id });
        }
        catch (Exception ex) { ModelState.AddModelError(string.Empty, ex.Message); await LoadAsync(ct); return Page(); }
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        try
        {
            if (IsDirectBuy)
            {
                var book = await api.GetBookAsync(Input.DirectBookId!, ct);
                if (book != null && book.AvailableStock > 0)
                {
                    int qty = Math.Clamp(Input.DirectQuantity ?? 1, 1, Math.Min(99, book.AvailableStock));
                    Lines = [new StoreCartLineDto(book.Id, book.Title, book.Author, book.Price, qty, book.AvailableStock, book.Price * qty, book.CoverImagePath)];
                    await LoadOrderPromotionPreviewAsync(ct);
                    return;
                }
                Lines = [];
                return;
            }

            var token = await EnsureCustomerTokenAsync(api, ct);
            try
            {
                Lines = await api.GetCartAsync(token, ct);
            }
            catch (Exception ex) when (CustomerWebApiClient.IsUnauthorizedException(ex))
            {
                token = await EnsureCustomerTokenAsync(api, ct, forceRefresh: true);
                Lines = await api.GetCartAsync(token, ct);
            }

            await LoadOrderPromotionPreviewAsync(ct);
        }
        catch { Lines = []; }
    }

    private async Task LoadOrderPromotionPreviewAsync(CancellationToken ct)
    {
        OrderDiscountPercent = 0m;
        OrderPromoName = string.Empty;
        OrderMinAmount = 0m;

        if (Lines.Count == 0 || Subtotal <= 0) return;

        try
        {
            var promotions = await api.GetPromotionsAsync(ct);
            var now = DateTime.UtcNow;
            foreach (var promo in promotions)
            {
                if (promo.StartsAt > now || promo.EndsAt < now) continue;
                if (promo.OrderRules == null) continue;

                foreach (var rule in promo.OrderRules)
                {
                    if (Subtotal >= rule.MinimumOrderAmount && rule.DiscountPercent > OrderDiscountPercent)
                    {
                        OrderDiscountPercent = rule.DiscountPercent;
                        OrderPromoName = promo.Name;
                        OrderMinAmount = rule.MinimumOrderAmount;
                    }
                }
            }
        }
        catch { }
    }

    public sealed class CheckoutInput
    {
        public string? DirectBookId { get; set; }
        public int? DirectQuantity { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên người nhận."), StringLength(100, MinimumLength = 2), Display(Name = "Họ và tên người nhận")]
        public string ReceiverName { get; set; } = string.Empty;
        [Required, StringLength(500, MinimumLength = 8), Display(Name = "Địa chỉ nhận hàng")]
        public string ShippingAddress { get; set; } = string.Empty;
        [Required, Phone, StringLength(30), Display(Name = "Số điện thoại người nhận")]
        public string ReceiverPhone { get; set; } = string.Empty;
        [Required, Display(Name = "Phương thức thanh toán")]
        public string PaymentMethod { get; set; } = "CashOnDelivery";
        [StringLength(40), Display(Name = "Mã voucher")]
        public string? VoucherCode { get; set; }
    }
}
