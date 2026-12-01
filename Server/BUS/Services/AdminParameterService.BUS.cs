using TrangSach.DAO;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS;

/// <summary>
/// Dá»‹ch vá»¥ quáº£n lÃ½ tham sá»‘ há»‡ thá»‘ng (báº£ng ThamSo) - YÃªu cáº§u 9 Äá»“ Ã¡n.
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

    public string GetParameter(string name) => _parameterDao.GetValue(name);

    public void SaveParameter(string name, string value, string description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("TÃªn tham sá»‘ khÃ´ng Ä‘Æ°á»£c rá»—ng.", nameof(name));

        _parameterDao.SetValue(name.Trim(), value.Trim(), description);
    }
}
