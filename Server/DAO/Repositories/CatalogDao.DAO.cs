using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

/// <summary>
/// Mặt tiền tương thích ngược cho danh mục Sách & Tham chiếu.
/// Các thao tác cụ thể đã được tách ra:
/// - BookDao: Quản lý Sách (Sach, TacGiaSach)
/// - CategoryDao: Quản lý Thể loại (LoaiSach)
/// - AuthorDao: Quản lý Tác giả (TacGia)
/// - PublisherDao: Quản lý Nhà xuất bản (NhaXuatBan)
/// </summary>
public class CatalogDao
{
    private readonly BookDao _bookDao = new();
    private readonly CategoryDao _categoryDao = new();
    private readonly AuthorDao _authorDao = new();
    private readonly PublisherDao _publisherDao = new();

    // 1. SÁCH (Ủy quyền sang BookDao)
    public List<BookItemDto> GetAllBooks() => _bookDao.GetAllBooks();
    public BookEditDetailsDto? GetBookForEdit(string id) => _bookDao.GetBookForEdit(id);
    public void InsertBook(string id, BookManagementCommandDto cmdDto) => _bookDao.InsertBook(id, cmdDto);
    public void UpdateBook(string id, BookManagementCommandDto cmdDto) => _bookDao.UpdateBook(id, cmdDto);
    public void SetBookVisibility(string id, bool isActive) => _bookDao.SetBookVisibility(id, isActive);
    public bool BookHasTransactions(string bookId) => _bookDao.BookHasTransactions(bookId);
    public void DeleteBook(string id) => _bookDao.DeleteBook(id);
    public List<(string BookId, string Title, decimal Price, int Stock)> GetBooksForOrder(string[] bookIds) => _bookDao.GetBooksForOrder(bookIds);
    public (string BookId, string Title, string Author, decimal Price, int Stock, string? CoverImagePath)? GetBookForDirectBuy(string bookId) 
        => _bookDao.GetBookForDirectBuy(bookId);
    public (string BookId, string Title, decimal Price, int Stock)? GetBookForCart(string bookId) => _bookDao.GetBookForCart(bookId);

    // 2. THỂ LOẠI (Ủy quyền sang CategoryDao)
    public List<CategoryOptionDto> GetAllCategories() => _categoryDao.GetAllCategories();
    public List<ManagerCategoryDto> GetAllCategoryDetails() => _categoryDao.GetAllCategoryDetails();
    public void InsertCategory(string id, string name) => _categoryDao.InsertCategory(id, name);
    public void UpdateCategory(string id, string name) => _categoryDao.UpdateCategory(id, name);
    public void DeleteCategory(string id) => _categoryDao.DeleteCategory(id);
    public bool CategoryExists(string id) => _categoryDao.CategoryExists(id);
    public bool CategoryHasBooks(string id) => _categoryDao.CategoryHasBooks(id);

    // 3. TÁC GIẢ (Ủy quyền sang AuthorDao)
    public List<IdNameOptionDto> GetAllAuthors() => _authorDao.GetAllAuthors();
    public List<ManagerAuthorDto> GetAllAuthorDetails() => _authorDao.GetAllAuthorDetails();
    public List<ManagerAuthorDto> GetAuthorsByBookId(string bookId) => _authorDao.GetAuthorsByBookId(bookId);
    public int InsertAuthor(string name, string? biography) => _authorDao.InsertAuthor(name, biography);
    public void UpdateAuthor(int id, string name, string? biography) => _authorDao.UpdateAuthor(id, name, biography);
    public void DeleteAuthor(int id) => _authorDao.DeleteAuthor(id);
    public bool AuthorHasBooks(int id) => _authorDao.AuthorHasBooks(id);

    // 4. NHÀ XUẤT BẢN (Ủy quyền sang PublisherDao)
    public List<IdNameOptionDto> GetAllPublishers() => _publisherDao.GetAllPublishers();
    public List<ManagerPublisherDto> GetAllPublisherDetails() => _publisherDao.GetAllPublisherDetails();
    public int InsertPublisher(string name, string? address) => _publisherDao.InsertPublisher(name, address);
    public void UpdatePublisher(int id, string name, string? address) => _publisherDao.UpdatePublisher(id, name, address);
    public void DeletePublisher(int id) => _publisherDao.DeletePublisher(id);
    public bool PublisherHasBooks(int id) => _publisherDao.PublisherHasBooks(id);
}
