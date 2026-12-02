using System;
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
        private readonly BookDao _bookDao;
        private List<BookItemDto> _books = new();

        public AdminBookService() : this(new BookDao()) { }

        public AdminBookService(BookDao bookDao)
        {
            _bookDao = bookDao;
        }

        public AdminBookService(BookStoreDao dao) : this(dao.Books) { }

        public List<BookItemDto> Books => _books;

        // ----------------------------------------------------------------
        // ----------------------------------------------------------------
        // 1. CRUD cơ bản (Đọc - Thêm - Sửa - Xóa)
        // ----------------------------------------------------------------
        public List<BookItemDto> GetBooks()
        {
            if (_books.Count == 0) 
            {
                _books = _bookDao.GetAllBooks();
            }
            return _books;
        }

        public BookEditDetailsDto? GetBookForEdit(string id)
        {
            return _bookDao.GetBookForEdit(id);
        }

        public BookItemDto CreateBook(BookManagementCommandDto command)
        {
            var err = Validate(command);
            if (err != null) throw new ArgumentException(err);

            var id = $"S{Convert.ToHexString(RandomNumberGenerator.GetBytes(6))}";
            _bookDao.InsertBook(id, command);

            _books = _bookDao.GetAllBooks();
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

            _bookDao.UpdateBook(id, command);
            _books = _bookDao.GetAllBooks();
        }

        public void DeleteBook(string id)
        {
            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách cần xóa.");

            // Kiểm tra ràng buộc toàn vẹn dữ liệu
            if (_bookDao.BookHasTransactions(id))
            {
                throw new InvalidOperationException($"Sách '{existing.Title}' đã phát sinh hóa đơn bán hàng hoặc phiếu nhập kho; không thể xóa khỏi hệ thống. Vui lòng sử dụng tính năng 'Ẩn sách' để ngừng kinh doanh.");
            }

            _bookDao.DeleteBook(id);
            _books = _bookDao.GetAllBooks();
        }

        // ----------------------------------------------------------------
        // 2. Nghiệp vụ bổ sung & Tìm kiếm (Ẩn/Hiện - Tìm cơ bản - Tìm nâng cao)
        // ----------------------------------------------------------------
        public void HideBook(string id)
        {
            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách.");

            _bookDao.SetBookVisibility(id, false);
            _books = _bookDao.GetAllBooks();
        }

        public void SetVisibility(string id, BookVisibilityCommandDto command)
        {
            if (_books.Count == 0) GetBooks();
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) throw new KeyNotFoundException("Không tìm thấy sách.");

            _bookDao.SetBookVisibility(id, command.IsActive);
            _books = _bookDao.GetAllBooks();
        }

        /// <summary>
        /// Tìm kiếm sách theo từ khóa tại tầng BUS:
        /// Lọc danh sách sách trong RAM theo từ khóa trên Tiêu đề, Mã sách, Thể loại, Tác giả.
        /// </summary>
        public List<BookItemDto> SearchBooks(string keyword)
        {
            if (_books.Count == 0) GetBooks();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<BookItemDto>(_books);
            }

            var kw = keyword.Trim();
            var results = new List<BookItemDto>();
            foreach (var b in _books)
            {
                bool matchTitle = b.Title.Contains(kw, StringComparison.OrdinalIgnoreCase);
                bool matchId = b.Id.Contains(kw, StringComparison.OrdinalIgnoreCase);
                bool matchCategory = !string.IsNullOrEmpty(b.Category) && b.Category.Contains(kw, StringComparison.OrdinalIgnoreCase);
                bool matchAuthor = !string.IsNullOrEmpty(b.Author) && b.Author.Contains(kw, StringComparison.OrdinalIgnoreCase);

                if (matchTitle || matchId || matchCategory || matchAuthor)
                {
                    results.Add(b);
                }
            }
            return results;
        }

        /// <summary>
        /// Tìm kiếm nâng cao danh sách sách trên List trong RAM theo nhiều tiêu chí:
        /// từ khóa (tên, mã, tác giả, NXB, thể loại, ISBN), thể loại, NXB, tình trạng kho và khoảng giá.
        /// </summary>
        public static List<BookItemDto> SearchBooksAdvanced(
            List<BookItemDto> source,
            string? keyword = null,
            string? category = null,
            string? publisher = null,
            string? stockStatus = null,
            decimal? minPrice = null,
            decimal? maxPrice = null)
        {
            var result = new List<BookItemDto>();
            var kw = keyword?.Trim();

            foreach (var book in source)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    bool matched =
                        book.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        book.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        book.Author.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        book.Category.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        book.Publisher.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        book.Isbn.Contains(kw, StringComparison.OrdinalIgnoreCase);
                    if (!matched) continue;
                }

                if (!string.IsNullOrWhiteSpace(category) &&
                    !string.Equals(book.Category, category, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrWhiteSpace(publisher) &&
                    !string.Equals(book.Publisher, publisher, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (stockStatus == "in" && book.AvailableStock <= 0) continue;
                if (stockStatus == "out" && book.AvailableStock > 0) continue;

                if (minPrice.HasValue && minPrice.Value > 0 && book.Price < minPrice.Value) continue;
                if (maxPrice.HasValue && maxPrice.Value > 0 && book.Price > maxPrice.Value) continue;

                result.Add(book);
            }

            return result;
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
