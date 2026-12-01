using System;
using System.Collections.Generic;
using System.Linq;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminVoucherService
    {
        private readonly PromotionDao _promotionDao;

        // Danh sách voucher được load vào RAM
        private List<VoucherSummaryDto> _vouchers = new();

        public AdminVoucherService() : this(new PromotionDao()) { }

        public AdminVoucherService(PromotionDao promotionDao)
        {
            _promotionDao = promotionDao;
        }

        public AdminVoucherService(BookStoreDao dao) : this(dao.Promotions) { }

        // ---- READ ----
        public List<VoucherSummaryDto> GetVouchers() => _vouchers;

        // ----------------------------------------------------------------
        // Synchronous Methods (Phong cách thiết kế 3 lớp truyền thống)
        // ----------------------------------------------------------------
        public List<VoucherSummaryDto> GetAllVouchersList()
        {
            if (_vouchers.Count == 0) _vouchers = _promotionDao.GetAllVouchers();
            return _vouchers;
        }

        public string CreateVoucher(CreateVoucherDto command)
        {
            var code = string.IsNullOrWhiteSpace(command.Code)
                ? $"VCH{DateTime.UtcNow:yyMMddHHmmss}"
                : command.Code.Trim().ToUpperInvariant();

            if (code.Length > 50)
                throw new ArgumentException("Mã voucher không được vượt quá 50 ký tự.");

            var status = string.IsNullOrWhiteSpace(command.Status) ? "Active" : command.Status.Trim();
            if (status.Length > 30)
                throw new ArgumentException("Trạng thái không hợp lệ.");

            if (command.MaxUsageCount is < 1 or > 1000000)
                throw new ArgumentException("Số lượt sử dụng tối đa phải từ 1 đến 1.000.000.");

            if (string.IsNullOrWhiteSpace(command.PromotionId))
                throw new ArgumentException("Voucher bắt buộc phải thuộc một chương trình khuyến mãi (CTKM).");

            if (!command.DiscountPercent.HasValue || command.DiscountPercent.Value <= 0 || command.DiscountPercent.Value > 100)
                throw new ArgumentException("Phần trăm giảm giá của voucher trong CTKM phải từ 0.1% đến 100%.");

            var existing = _promotionDao.FindVoucher(code);
            if (existing != null)
                throw new InvalidOperationException($"Mã voucher '{code}' đã tồn tại trong hệ thống.");

            _promotionDao.InsertVoucher(code, status, command.ExpiresAt, command.MaxUsageCount, command.PromotionId, command.DiscountPercent);

            // Invalidate cache
            _vouchers.Clear();
            return code;
        }

        public void Update(string id, VoucherUpdateCommandDto command)
        {
            if (string.IsNullOrWhiteSpace(command.Status) || command.Status.Trim().Length > 30)
                throw new ArgumentException("Trạng thái voucher không hợp lệ.");

            if (command.MaxUsageCount != null && (command.MaxUsageCount < 1 || command.MaxUsageCount > 1000000))
                throw new ArgumentException("Giới hạn lượt dùng voucher phải từ 1 đến 1.000.000.");

            if (_vouchers.Count == 0) GetAllVouchersList();
            var cached = _vouchers.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy voucher.");

            if (command.MaxUsageCount != null && command.MaxUsageCount < cached.UsageCount)
                throw new ArgumentException("Giới hạn lượt dùng không được nhỏ hơn số lượt đã sử dụng.");

            _promotionDao.UpdateVoucher(id, command.Status.Trim(), command.ExpiresAt, command.MaxUsageCount);

            cached.Status = command.Status.Trim();
            cached.ExpiresAt = command.ExpiresAt;
            cached.MaxUsageCount = command.MaxUsageCount;
        }

        public void Delete(string id)
        {
            if (_vouchers.Count == 0) GetAllVouchersList();
            var cached = _vouchers.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy voucher.");

            if (_promotionDao.VoucherHasBeenUsed(id))
                throw new InvalidOperationException("Voucher đã được dùng trong đơn hàng; hãy chuyển trạng thái sang ngừng sử dụng.");

            _promotionDao.DeleteVoucher(id);
            _vouchers.RemoveAll(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Tìm kiếm nâng cao danh sách voucher trên List trong RAM theo từ khóa, trạng thái và tình trạng hiệu lực.
        /// </summary>
        public static List<ManagerVoucherDto> SearchVouchersAdvanced(
            List<ManagerVoucherDto> source,
            string? keyword = null,
            string? status = null,
            string? validity = null)
        {
            var result = new List<ManagerVoucherDto>();
            var kw = keyword?.Trim();
            var now = DateTime.Now;

            foreach (var voucher in source)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    bool matched =
                        voucher.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        voucher.Status.Contains(kw, StringComparison.OrdinalIgnoreCase);

                    if (!matched && voucher.Promotions != null)
                    {
                        foreach (var p in voucher.Promotions)
                            if (p.Contains(kw, StringComparison.OrdinalIgnoreCase)) { matched = true; break; }
                    }

                    if (!matched) continue;
                }

                if (!string.IsNullOrWhiteSpace(status) &&
                    !string.Equals(voucher.Status, status, StringComparison.OrdinalIgnoreCase))
                    continue;

                bool isValid = (voucher.ExpiresAt is null || voucher.ExpiresAt >= now)
                    && (voucher.MaxUsageCount is null || voucher.UsageCount < voucher.MaxUsageCount);

                if (validity == "valid" && !isValid) continue;
                if (validity == "expired" && isValid) continue;

                result.Add(voucher);
            }

            return result;
        }
    }
}
