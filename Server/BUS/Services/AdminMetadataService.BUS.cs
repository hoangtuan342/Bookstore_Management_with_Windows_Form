using System.Security.Cryptography;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS;

public class AdminMetadataService
{
    private readonly BookStoreDao dao;
    private List<ManagerCategoryDto> _categories = new();
    private List<ManagerAuthorDto> _authors = new();
    private List<ManagerPublisherDto> _publishers = new();

    public AdminMetadataService(BookStoreDao dao)
    {
        this.dao = dao;
    }

    public List<ManagerCategoryDto> GetCategories() => _categories;
    public List<ManagerAuthorDto> GetAuthors() => _authors;
    public List<ManagerPublisherDto> GetPublishers() => _publishers;

    public List<ManagerCategoryDto> GetAllCategoriesList()
    {
        if (_categories.Count == 0) _categories = dao.Categories.GetAllCategoryDetails();
        return _categories;
    }

    public List<ManagerAuthorDto> GetAllAuthorsList()
    {
        if (_authors.Count == 0) _authors = dao.Authors.GetAllAuthorDetails();
        return _authors;
    }

    public List<ManagerPublisherDto> GetAllPublishersList()
    {
        if (_publishers.Count == 0) _publishers = dao.Publishers.GetAllPublisherDetails();
        return _publishers;
    }

    // 1. THỂ LOẠI
    public string CreateCategory(SaveCategoryDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 120)
            throw new ArgumentException("Tên loại sách cần từ 2 đến 120 ký tự.");

        string id;
        if (!string.IsNullOrWhiteSpace(command.Id))
        {
            id = command.Id.Trim();
            if (id.Length > 20) throw new ArgumentException("Mã loại sách không được vượt quá 20 ký tự.");
        }
        else
        {
            id = $"TL{Convert.ToHexString(RandomNumberGenerator.GetBytes(4))}";
        }

        if (_categories.Any(x => x.Id == id) || dao.Categories.CategoryExists(id))
            throw new InvalidOperationException("Mã loại sách đã tồn tại.");

        dao.Categories.InsertCategory(id, command.Name.Trim());
        _categories.Add(new ManagerCategoryDto(id, command.Name.Trim()));
        return id;
    }

    public void UpdateCategory(string id, SaveCategoryDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 120)
            throw new ArgumentException("Tên loại sách cần từ 2 đến 120 ký tự.");

        if (_categories.Count == 0) GetAllCategoriesList();
        var cached = _categories.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy loại sách.");

        dao.Categories.UpdateCategory(id, command.Name.Trim());
        cached.Name = command.Name.Trim();
    }

    public void DeleteCategory(string id)
    {
        if (_categories.Count == 0) GetAllCategoriesList();
        var cached = _categories.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy loại sách.");

        if (dao.Categories.CategoryHasBooks(id))
            throw new InvalidOperationException("Không thể xóa loại sách đang có đầu sách liên kết.");

        dao.Categories.DeleteCategory(id);
        _categories.RemoveAll(x => x.Id == id);
    }

    // 2. TÁC GIẢ
    public int CreateAuthor(SaveAuthorDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 120)
            throw new ArgumentException("Tên tác giả cần từ 2 đến 120 ký tự.");

        var id = dao.Authors.InsertAuthor(command.Name.Trim(), command.Biography?.Trim());
        _authors.Add(new ManagerAuthorDto(id, command.Name.Trim(), command.Biography?.Trim()));
        return id;
    }

    public void UpdateAuthor(int id, SaveAuthorDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 120)
            throw new ArgumentException("Tên tác giả cần từ 2 đến 120 ký tự.");

        if (_authors.Count == 0) GetAllAuthorsList();
        var cached = _authors.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy tác giả.");

        dao.Authors.UpdateAuthor(id, command.Name.Trim(), command.Biography?.Trim());
        cached.Name = command.Name.Trim();
        cached.Biography = command.Biography?.Trim();
    }

    public void DeleteAuthor(int id)
    {
        if (_authors.Count == 0) GetAllAuthorsList();
        var cached = _authors.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy tác giả.");

        if (dao.Authors.AuthorHasBooks(id))
            throw new InvalidOperationException("Không thể xóa tác giả đang gắn với đầu sách.");

        dao.Authors.DeleteAuthor(id);
        _authors.RemoveAll(x => x.Id == id);
    }

    // 3. NHÀ XUẤT BẢN
    public int CreatePublisher(SavePublisherDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 150)
            throw new ArgumentException("Tên nhà xuất bản cần từ 2 đến 150 ký tự.");

        var id = dao.Publishers.InsertPublisher(command.Name.Trim(), command.Address?.Trim());
        _publishers.Add(new ManagerPublisherDto(id, command.Name.Trim(), command.Address?.Trim()));
        return id;
    }

    public void UpdatePublisher(int id, SavePublisherDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2 || command.Name.Trim().Length > 150)
            throw new ArgumentException("Tên nhà xuất bản cần từ 2 đến 150 ký tự.");

        if (_publishers.Count == 0) GetAllPublishersList();
        var cached = _publishers.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy nhà xuất bản.");

        dao.Publishers.UpdatePublisher(id, command.Name.Trim(), command.Address?.Trim());
        cached.Name = command.Name.Trim();
        cached.Address = command.Address?.Trim();
    }

    public void DeletePublisher(int id)
    {
        if (_publishers.Count == 0) GetAllPublishersList();
        var cached = _publishers.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy nhà xuất bản.");

        if (dao.Publishers.PublisherHasBooks(id))
            throw new InvalidOperationException("Không thể xóa nhà xuất bản đang gắn với đầu sách.");

        dao.Publishers.DeletePublisher(id);
        _publishers.RemoveAll(x => x.Id == id);
    }
}
