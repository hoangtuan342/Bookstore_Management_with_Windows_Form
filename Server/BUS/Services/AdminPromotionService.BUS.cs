using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminPromotionService
    {
        private readonly PromotionDao _promotionDao;

        // Danh sách khuyến mãi được load vào RAM
        private List<ManagerPromotionDto> _promotions = new();

        public AdminPromotionService() : this(new PromotionDao()) { }

        public AdminPromotionService(PromotionDao promotionDao)
        {
            _promotionDao = promotionDao;
        }

        public AdminPromotionService(BookStoreDao dao) : this(dao.Promotions) { }

        // ---- READ ----
        public List<ManagerPromotionDto> GetPromotions() => _promotions;

        // ----------------------------------------------------------------
        // Synchronous Methods (Phong cách thiết kế 3 lớp truyền thống)
        // ----------------------------------------------------------------
        public List<ManagerPromotionDto> GetAllPromotionsList()
        {
            if (_promotions.Count == 0) _promotions = _promotionDao.GetAllPromotions();
            return _promotions;
        }

        public string Create(CreatePromotionDto command)
        {
            if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 180)
                throw new ArgumentException("Tên chương trình khuyến mãi phải từ 2 đến 180 ký tự.");

            if (command.BookDiscountPercent != null && (command.BookDiscountPercent < 0 || command.BookDiscountPercent > 90))
                throw new ArgumentException("Mức giảm theo sách phải từ 0% đến 90%.");

            if (command.OrderDiscountPercent != null && (command.OrderDiscountPercent < 0 || command.OrderDiscountPercent > 90))
                throw new ArgumentException("Mức giảm theo hóa đơn phải từ 0% đến 90%.");

            if (command.VoucherDiscountPercent != null && (command.VoucherDiscountPercent < 0 || command.VoucherDiscountPercent > 90))
                throw new ArgumentException("Mức giảm theo voucher phải từ 0% đến 90%.");

            if (command.MinimumOrderAmount != null && (command.MinimumOrderAmount < 0 || command.MinimumOrderAmount > 999999999))
                throw new ArgumentException("Giá trị đơn tối thiểu không hợp lệ.");

            if (command.VoucherCode != null && command.VoucherCode.Length > 40)
                throw new ArgumentException("Mã voucher không được vượt quá 40 ký tự.");

            if (command.VoucherMaxUses != null && (command.VoucherMaxUses < 1 || command.VoucherMaxUses > 1000000))
                throw new ArgumentException("Số lượt sử dụng voucher phải từ 1 đến 1.000.000.");

            if (command.EndsAt <= command.StartsAt)
                throw new ArgumentException("Thời điểm kết thúc phải sau thời điểm bắt đầu.");

            var id = $"KM{DateTime.UtcNow:yyyyMMddHHmmss}{Convert.ToHexString(RandomNumberGenerator.GetBytes(2))}";

            (string BookId, decimal DiscountPercent)? bookRule = null;
            if (command.BookDiscountPercent != null && command.BookDiscountPercent > 0 && !string.IsNullOrWhiteSpace(command.BookId))
                bookRule = (command.BookId.Trim(), command.BookDiscountPercent.Value);

            (decimal MinOrder, decimal DiscountPercent)? orderRule = null;
            if (command.MinimumOrderAmount != null && command.MinimumOrderAmount > 0 && command.OrderDiscountPercent != null && command.OrderDiscountPercent > 0)
                orderRule = (command.MinimumOrderAmount.Value, command.OrderDiscountPercent.Value);

            (string Code, decimal DiscountPercent, int? MaxUses)? voucherRule = null;
            if (!string.IsNullOrWhiteSpace(command.VoucherCode) && command.VoucherDiscountPercent != null && command.VoucherDiscountPercent > 0)
                voucherRule = (command.VoucherCode.Trim(), command.VoucherDiscountPercent.Value, command.VoucherMaxUses);

            _promotionDao.InsertPromotion(id, command.Name.Trim(), command.StartsAt, command.EndsAt, bookRule, orderRule, voucherRule);

            // Nếu truyền danh sách quy tắc chi tiết phong phú (Master-Detail)
            if ((command.BookRules != null && command.BookRules.Count > 0) ||
                (command.OrderRules != null && command.OrderRules.Count > 0) ||
                (command.VoucherRules != null && command.VoucherRules.Count > 0))
            {
                _promotionDao.UpdatePromotionRules(id,
                    command.BookRules ?? new List<PromotionBookRuleDto>(),
                    command.OrderRules ?? new List<PromotionOrderRuleDto>(),
                    command.VoucherRules ?? new List<PromotionVoucherRuleDto>());
            }

            _promotions = _promotionDao.GetAllPromotions();
            return id;
        }

        public void UpdateDetails(string id, UpdatePromotionDetailsDto command)
        {
            if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 180)
                throw new ArgumentException("Tên chương trình khuyến mãi không hợp lệ.");
            if (command.EndsAt <= command.StartsAt)
                throw new ArgumentException("Thời điểm kết thúc phải sau thời điểm bắt đầu.");

            if (_promotions.Count == 0) GetAllPromotionsList();
            var cached = _promotions.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy chương trình khuyến mãi.");

            _promotionDao.UpdatePromotionDetails(id, command.Name.Trim(), command.StartsAt, command.EndsAt);
            cached.Name = command.Name.Trim();
            cached.StartsAt = command.StartsAt;
            cached.EndsAt = command.EndsAt;
        }

        public void Update(string id, UpdatePromotionDetailsDto command) => UpdateDetails(id, command);

        public void UpdateRules(string id, UpdatePromotionRulesDto command)
        {
            if (_promotions.Count == 0) GetAllPromotionsList();
            var cached = _promotions.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy chương trình khuyến mãi.");

            foreach (var b in command.Books)
            {
                if (string.IsNullOrWhiteSpace(b.BookId) || b.DiscountPercent <= 0 || b.DiscountPercent > 90)
                    throw new ArgumentException("Quy tắc giảm theo sách cần có mã sách hợp lệ và mức giảm từ trên 0 đến 90%.");
            }
            foreach (var o in command.Orders)
            {
                if (o.MinimumOrderAmount <= 0 || o.DiscountPercent <= 0 || o.DiscountPercent > 90)
                    throw new ArgumentException("Quy tắc giảm theo hóa đơn cần ngưỡng đơn dương và mức giảm từ trên 0 đến 90%.");
            }
            foreach (var v in command.Vouchers)
            {
                if (string.IsNullOrWhiteSpace(v.VoucherId) || v.DiscountPercent <= 0 || v.DiscountPercent > 90)
                    throw new ArgumentException("Quy tắc giảm theo voucher cần mã voucher hợp lệ và mức giảm từ trên 0 đến 90%.");
            }

            _promotionDao.UpdatePromotionRules(id, command.Books, command.Orders, command.Vouchers);
            _promotions = _promotionDao.GetAllPromotions();
        }

        public void Delete(string id)
        {
            if (_promotions.Count == 0) GetAllPromotionsList();
            var cached = _promotions.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy chương trình khuyến mãi.");

            _promotionDao.DeletePromotion(id);
            _promotions.RemoveAll(x => x.Id == id);
        }

        /// <summary>
        /// Tìm kiếm nâng cao danh sách chương trình khuyến mãi trên List trong RAM theo từ khóa và giai đoạn hiệu lực.
        /// </summary>
        public static List<ManagerPromotionDto> SearchPromotionsAdvanced(
            List<ManagerPromotionDto> source,
            string? keyword = null,
            string? period = null)
        {
            var result = new List<ManagerPromotionDto>();
            var kw = keyword?.Trim();
            var now = DateTime.Now;

            foreach (var promo in source)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    bool matched =
                        promo.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        promo.Name.Contains(kw, StringComparison.OrdinalIgnoreCase);

                    if (!matched && promo.BookOffers != null)
                    {
                        foreach (var offer in promo.BookOffers)
                            if (offer.Contains(kw, StringComparison.OrdinalIgnoreCase)) { matched = true; break; }
                    }
                    if (!matched && promo.OrderOffers != null)
                    {
                        foreach (var offer in promo.OrderOffers)
                            if (offer.Contains(kw, StringComparison.OrdinalIgnoreCase)) { matched = true; break; }
                    }
                    if (!matched && promo.Vouchers != null)
                    {
                        foreach (var v in promo.Vouchers)
                            if (v.Contains(kw, StringComparison.OrdinalIgnoreCase)) { matched = true; break; }
                    }

                    if (!matched) continue;
                }

                if (period == "active" && !(promo.StartsAt <= now && promo.EndsAt >= now)) continue;
                if (period == "upcoming" && !(promo.StartsAt > now)) continue;
                if (period == "ended" && !(promo.EndsAt < now)) continue;

                result.Add(promo);
            }

            return result;
        }
    }
}
