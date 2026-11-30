using TrangSach.DAO;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS;

/// <summary>
/// Dịch vụ quản lý tham số hệ thống (bảng ThamSo) - Yêu cầu 9 Đồ án.
/// </summary>
public class AdminParameterService
{
    private readonly ParameterDao _parameterDao;

    public AdminParameterService() : this(new ParameterDao()) { }

    public AdminParameterService(ParameterDao parameterDao)
    {
        _parameterDao = parameterDao;
    }

    public AdminParameterService(BookStoreDao dao) : this(dao.Parameters) { }

    public List<SystemParameterDto> GetAllParameters() => _parameterDao.GetAllParameters();

    public string? GetParameter(string name) => _parameterDao.GetValue(name);

    public void SaveParameter(string name, string value, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên tham số không được rỗng.", nameof(name));

        _parameterDao.SetValue(name.Trim(), value.Trim(), description);
    }
}
