using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    /// <summary>
    /// Service quản lý sách. Giữ danh sách BookItemDto trong RAM,
    /// lưu danh sách trong RAM theo mô hình 3 lớp đồng bộ, cập nhật List khi có thay đổi.
    /// </summary>
    public sealed class AdminBookService
    {
        private readonly CatalogDao _catalogDao;
        private List<BookItemDto> _books = new();

        public AdminBookService() : this(new CatalogDao()) { }

        public AdminBookService(CatalogDao catalogDao)
        {
            _catalogDao = catalogDao;
        }

        public AdminBookService(BookStoreDao dao) : this(dao.Catalog) { }

        public List<BookItemDto> Books => _books;

        // ----------------------------------------------------------------
        // Synchronous Methods (Phong cách thiết kế 3 lớp truyền thống)
        // ----------------------------------------------------------------
        public List<BookItemDto> GetBooks()
        {
            if (_books.Count == 0) _books = _catalogDao.GetAllBooks();
            return _books;
        }

        /// <summary>
        /// Tìm kiếm sách trên cấu trúc ArrayList theo đúng Yêu cầu 2 của Đề án:
        /// "2. Tìm kiếm trên ArrayList -> viết trong BUS"
        /// Chuyển đổi danh sách sách trong RAM sang ArrayList và lọc tuần tự theo từ khóa.
        /// </summary>
        public ArrayList SearchBooksByArrayList(string keyword)
        {
            if (_books.Count == 0) GetBooks();
            var arrayList = new ArrayList(_books);
            var results = new ArrayList();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return arrayList;
            }

            var kw = keyword.Trim();
            foreach (var item in arrayList)
            {
                if (item is BookItemDto b)
                {
                    if (b.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        b.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrEmpty(b.Category) && b.Category.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(b.Author) && b.Author.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                    {
                        results.Add(b);
                    }
                }
            }
            return results;
        }

        public BookEditDetailsDto? GetBookForEdit(string id)
        {
            return _catalogDao.GetBookForEdit(id);
        }

        public BookItemDto CreateBook(BookManagementCommandDto command)
        {
            var err = Validate(command);
            if (err != null) throw new ArgumentException(err);

            var id = $"S{Convert.ToHexString(RandomNumberGenerator.GetBytes(6))}";
            _catalogDao.InsertBook(id, command);

            _books = _catalogDao.GetAllBooks();
            var created = _books.FirstOrDefault(b => b.Id == id);
            if (created == null) throw new InvalidOperationException("Không thể tải sách vừa tạo.");
            return created;
        }

        public void UpdateBook(string id, BookManagementCommandDto command)
        {
            var err = Validate(command);
            if (err != null) throw new ArgumentException(err);

            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách cần cập nhật.");

            _catalogDao.UpdateBook(id, command);
            _books = _catalogDao.GetAllBooks();
        }

        public void HideBook(string id)
        {
            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách.");

            _catalogDao.SetBookVisibility(id, false);
            _books = _catalogDao.GetAllBooks();
        }

        public void DeleteBook(string id)
        {
            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách cần xóa.");

            // Kiểm tra ràng buộc toàn vẹn dữ liệu
            if (_catalogDao.BookHasTransactions(id))
            {
                throw new InvalidOperationException($"Sách '{existing.Title}' đã phát sinh hóa đơn bán hàng hoặc phiếu nhập kho; không thể xóa khỏi hệ thống. Vui lòng sử dụng tính năng 'Ẩn sách' để ngừng kinh doanh.");
            }

            _catalogDao.DeleteBook(id);
            _books = _catalogDao.GetAllBooks();
        }

        public void SetVisibility(string id, BookVisibilityCommandDto command)
        {
            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách.");

            _catalogDao.SetBookVisibility(id, command.IsActive);
            _books = _catalogDao.GetAllBooks();
        }
        private static string? Validate(BookManagementCommandDto c)
        {
            if (string.IsNullOrWhiteSpace(c.Title) || c.Title.Trim().Length > 250)
                return "Tên sách phải có từ 1 đến 250 ký tự.";
            if (c.SalePrice <= 0 || c.SalePrice > 999_999_999)
                return "Giá bán phải lớn hơn 0 và không vượt quá giới hạn.";
            if (string.IsNullOrWhiteSpace(c.Unit) || c.Unit.Trim().Length > 30)
                return "Đơn vị tính không hợp lệ.";
            if (string.IsNullOrWhiteSpace(c.CategoryId) || c.CategoryId.Trim().Length > 20)
                return "Mã thể loại không hợp lệ.";
            if (c.Description != null && c.Description.Trim().Length > 4000)
                return "Mô tả không được vượt quá 4.000 ký tự.";
            if (c.AuthorIds.Distinct().Count() != c.AuthorIds.Count)
                return "Không được chọn trùng tác giả.";
            return null;
        }
    }
}
