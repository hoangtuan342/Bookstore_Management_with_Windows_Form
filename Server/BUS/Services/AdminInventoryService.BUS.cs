using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminInventoryService
    {
        private readonly InventoryDao _inventoryDao;
        private readonly CategoryDao _categoryDao;
        private readonly AuthorDao _authorDao;
        private readonly PublisherDao _publisherDao;
        private readonly EmployeeDao _employeeDao;

        private List<SupplierOptionDto> _suppliers = new();
        private List<CategoryOptionDto> _categories = new();
        private List<IdNameOptionDto> _authors = new();
        private List<IdNameOptionDto> _publishers = new();
        private List<ManagerReceiptDto> _receipts = new();

        public AdminInventoryService() : this(new InventoryDao(), new CategoryDao(), new AuthorDao(), new PublisherDao(), new EmployeeDao()) { }

        public AdminInventoryService(InventoryDao inventoryDao, CategoryDao categoryDao, AuthorDao authorDao, PublisherDao publisherDao, EmployeeDao employeeDao)
        {
            _inventoryDao = inventoryDao;
            _categoryDao = categoryDao;
            _authorDao = authorDao;
            _publisherDao = publisherDao;
            _employeeDao = employeeDao;
        }

        public AdminInventoryService(BookStoreDao dao) : this(dao.Inventory, dao.Categories, dao.Authors, dao.Publishers, dao.Employees) { }

        public List<SupplierOptionDto> GetSuppliers() => _suppliers;
        public List<CategoryOptionDto> GetCategories() => _categories;
        public List<IdNameOptionDto> GetAuthors() => _authors;
        public List<IdNameOptionDto> GetPublishers() => _publishers;
        public List<ManagerReceiptDto> GetReceipts() => _receipts;

        public ManagerLookupsDto GetLookups()
        {
            if (_categories.Count == 0) _categories = _categoryDao.GetAllCategories();
            if (_authors.Count == 0) _authors = _authorDao.GetAllAuthors();
            if (_publishers.Count == 0) _publishers = _publisherDao.GetAllPublishers();
            if (_suppliers.Count == 0) _suppliers = _inventoryDao.GetAllSuppliers();

            return new ManagerLookupsDto(_categories, _authors, _publishers, _suppliers);
        }

        public List<SupplierOptionDto> GetAllSuppliersList()
        {
            if (_suppliers.Count == 0) _suppliers = _inventoryDao.GetAllSuppliers();
            return _suppliers;
        }

        public List<ManagerReceiptDto> GetAllReceiptsList()
        {
            if (_receipts.Count == 0) _receipts = _inventoryDao.GetRecentReceipts(100);
            return _receipts;
        }

        public SupplierOptionDto CreateSupplier(SupplierCommandDto command)
        {
            var err = ValidateSupplier(command);
            if (err != null) throw new ArgumentException(err);

            var id = $"NCC{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}";
            var dto = new SupplierOptionDto(id, command.Name.Trim(), command.PhoneNumber?.Trim());
            _inventoryDao.InsertSupplier(dto);
            _suppliers.Add(dto);
            return dto;
        }

        public void UpdateSupplier(string id, SupplierCommandDto command)
        {
            var err = ValidateSupplier(command);
            if (err != null) throw new ArgumentException(err);

            if (_suppliers.Count == 0) GetAllSuppliersList();
            var cached = _suppliers.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy nhà cung cấp.");

            _inventoryDao.UpdateSupplier(id, command);
            cached.Name = command.Name.Trim();
            cached.PhoneNumber = command.PhoneNumber?.Trim();
        }

        public void DeleteSupplier(string id)
        {
            if (_suppliers.Count == 0) GetAllSuppliersList();
            var cached = _suppliers.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy nhà cung cấp.");

            if (_inventoryDao.SupplierHasReceipts(id))
                throw new InvalidOperationException("Nhà cung cấp đã có phiếu nhập hàng; không thể xóa.");

            _inventoryDao.DeleteSupplier(id);
            _suppliers.RemoveAll(x => x.Id == id);
        }

        public ManagerReceiptDto CreateReceipt(ReceiptCommandDto command, int? accountId = null)
        {
            var err = ValidateReceipt(command);
            if (err != null) throw new ArgumentException(err);

            if (_suppliers.Count == 0) GetAllSuppliersList();
            var supplier = _suppliers.FirstOrDefault(x => x.Id == command.SupplierId);
            if (supplier == null) throw new InvalidOperationException("Nhà cung cấp không tồn tại.");

            var receiptId = $"PNH{DateTime.UtcNow:yyyyMMddHHmmss}{Convert.ToHexString(RandomNumberGenerator.GetBytes(2))}";
            var now = DateTime.UtcNow;

            var lines = new List<(string BookId, int Quantity, decimal UnitCost, decimal LineTotal)>();
            var linesDtos = new List<ManagerReceiptLineDto>();
            decimal total = 0m;

            foreach (var l in command.Lines)
            {
                decimal lineTotal = l.UnitCost * l.Quantity;
                total += lineTotal;
                lines.Add((l.BookId, l.Quantity, l.UnitCost, lineTotal));
                linesDtos.Add(new ManagerReceiptLineDto(l.BookId, l.BookId, l.Quantity, l.UnitCost, lineTotal));
            }

            string? resolvedEmployeeId = command.EmployeeId;
            if (string.IsNullOrWhiteSpace(resolvedEmployeeId) && accountId.HasValue)
            {
                var emps = _employeeDao.GetAllEmployees();
                foreach (var e in emps)
                {
                    if (e.AccountId == accountId.Value)
                    {
                        resolvedEmployeeId = e.Id;
                        break;
                    }
                }
            }

            _inventoryDao.InsertReceipt(receiptId, now, resolvedEmployeeId, command.SupplierId, total, lines);

            string employeeName = "";
            if (!string.IsNullOrWhiteSpace(resolvedEmployeeId))
            {
                var emps = _employeeDao.GetAllEmployees();
                foreach (var emp in emps)
                {
                    if (emp.Id == resolvedEmployeeId)
                    {
                        employeeName = $"{emp.LastName} {emp.FirstName}".Trim();
                        break;
                    }
                }
            }

            var dto = new ManagerReceiptDto(receiptId, now, "Completed", command.SupplierId, supplier.Name, total, linesDtos, resolvedEmployeeId, employeeName);
            _receipts.Insert(0, dto);

            return dto;
        }

        public void UpdateReceipt(string id, ReceiptCommandDto command)
        {
            if (_receipts.Count == 0) GetAllReceiptsList();
            var cached = _receipts.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy phiếu nhập.");
        }

        public void CancelReceipt(string id)
        {
            if (_receipts.Count == 0) GetAllReceiptsList();
            var cached = _receipts.FirstOrDefault(x => x.Id == id);
            if (cached == null) throw new KeyNotFoundException("Không tìm thấy phiếu nhập.");
            cached.Status = "Cancelled";
        }

        /// <summary>
        /// Tìm kiếm nâng cao danh sách phiếu nhập hàng trên List trong RAM theo từ khóa, trạng thái, nhà cung cấp và khoảng ngày.
        /// </summary>
        public static List<ManagerReceiptDto> SearchReceiptsAdvanced(
            List<ManagerReceiptDto> source,
            string? keyword = null,
            string? status = null,
            string? supplierId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var result = new List<ManagerReceiptDto>();
            var kw = keyword?.Trim();

            foreach (var receipt in source)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    bool matched =
                        receipt.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        receipt.SupplierName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        receipt.SupplierId.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        receipt.Status.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (receipt.EmployeeId?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (receipt.EmployeeName?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false);

                    if (!matched && receipt.Lines != null)
                    {
                        foreach (var line in receipt.Lines)
                        {
                            if (line.BookId.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                                line.BookTitle.Contains(kw, StringComparison.OrdinalIgnoreCase))
                            {
                                matched = true;
                                break;
                            }
                        }
                    }

                    if (!matched) continue;
                }

                if (!string.IsNullOrWhiteSpace(status) &&
                    !string.Equals(receipt.Status, status, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrWhiteSpace(supplierId) &&
                    !string.Equals(receipt.SupplierId, supplierId, StringComparison.OrdinalIgnoreCase))
                    continue;

                var date = receipt.CreatedAt.ToLocalTime().Date;
                if (fromDate.HasValue && date < fromDate.Value.Date) continue;
                if (toDate.HasValue && date > toDate.Value.Date) continue;

                result.Add(receipt);
            }

            return result;
        }

                private static string? ValidateSupplier(SupplierCommandDto command)
        {
            if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 180)
                return "Tên nhà cung cấp cần từ 2 đến 180 ký tự.";
            if (command.PhoneNumber != null && command.PhoneNumber.Length > 30
                || (!string.IsNullOrWhiteSpace(command.PhoneNumber) && !new PhoneAttribute().IsValid(command.PhoneNumber)))
                return "Số điện thoại nhà cung cấp không hợp lệ.";
            return null;
        }

        private static string? ValidateReceipt(ReceiptCommandDto command)
        {
            if (string.IsNullOrWhiteSpace(command.SupplierId)) return "Cần chọn nhà cung cấp.";
            if (command.Lines.Count < 1 || command.Lines.Count > 1000) return "Phiếu nhập cần có từ 1 đến 1000 dòng sách.";
            foreach (var line in command.Lines)
            {
                if (string.IsNullOrWhiteSpace(line.BookId)) return "Dòng phiếu nhập thiếu mã sách.";
                if (line.Quantity < 1 || line.Quantity > 100000) return "Số lượng nhập phải từ 1 đến 100.000.";
                if (line.UnitCost <= 0 || line.UnitCost > 999_999_999) return "Đơn giá nhập không hợp lệ.";
            }
            return null;
        }
    }
}
