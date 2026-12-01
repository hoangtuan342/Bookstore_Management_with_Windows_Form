using System.Security.Cryptography;
using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;

namespace TrangSach.BUS;

public class AdminEmployeeService
{
    private readonly EmployeeDao _employeeDao;
    private readonly AccountDao _accountDao;
    private readonly IPasswordHashingService passwordHasher;
    private List<ManagerEmployeeDto> _employees = new();
    private List<StaffRoleOptionDto> _roles = new();

    public AdminEmployeeService() : this(new EmployeeDao(), new AccountDao(), new PasswordHashingService()) { }

    public AdminEmployeeService(EmployeeDao employeeDao, AccountDao accountDao, IPasswordHashingService passwordHasher)
    {
        _employeeDao = employeeDao;
        _accountDao = accountDao;
        this.passwordHasher = passwordHasher;
    }

    public AdminEmployeeService(BookStoreDao dao, IPasswordHashingService passwordHasher)
        : this(dao.Employees, dao.Accounts, passwordHasher) { }

    public List<ManagerEmployeeDto> GetEmployees() => _employees;
    public List<StaffRoleOptionDto> GetEmployeeRoles() => _roles;

    public List<ManagerEmployeeDto> GetAllEmployeesList()
    {
        if (_employees.Count == 0) _employees = _employeeDao.GetAllEmployees();
        return _employees;
    }

    public List<StaffRoleOptionDto> GetAllEmployeeRolesList()
    {
        if (_roles.Count == 0)
        {
            var dbRoles = _accountDao.GetAllRoles();
            var roleNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var r in dbRoles) roleNames.Add(r.Name);

            var result = new List<StaffRoleOptionDto>();
            foreach (var role in StaffPermissions.EmployeeRoles)
            {
                if (roleNames.Contains(role.Name))
                {
                    result.Add(new StaffRoleOptionDto(role.Name, role.Label));
                }
            }
            _roles = result;
        }
        return _roles;
    }

    public string CreateEmployee(SaveEmployeeDto command)
    {
        var validation = ValidateEmployee(command);
        if (validation != null) throw new ArgumentException(validation);

        int? accountId = null;
        if (HasAccount(command.UserName, command.Email, command.Password))
        {
            var accountError = ValidateNewAccount(command.UserName, command.Email, command.Password);
            if (accountError != null) throw new InvalidOperationException(accountError);

            var roleId = _accountDao.GetRoleIdByName(command.RoleName);
            if (!roleId.HasValue) throw new ArgumentException("Vai trÃ² nhÃ¢n viÃªn khÃ´ng há»£p lá»‡.");

            var hash = passwordHasher.Hash(command.UserName!.Trim(), command.Password!);
            accountId = _accountDao.CreateAccount(command.UserName.Trim(), command.Email!.Trim(), hash, roleId.Value, command.AccountLoginStatus ?? "Active");
        }

        var id = !string.IsNullOrWhiteSpace(command.Id) ? command.Id.Trim() : $"NV{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}";
        command.Id = id;
        _employeeDao.InsertEmployee(command, accountId);

        _employees.Add(new ManagerEmployeeDto(
            id, command.LastName.Trim(), command.FirstName.Trim(), command.BirthDate, command.AvatarPath,
            command.Address?.Trim() ?? "", command.AccountStatus, command.BaseSalary, accountId,
            command.UserName?.Trim() ?? "", command.Email?.Trim() ?? "", command.AccountLoginStatus ?? "Active", command.RoleName));

        return id;
    }

    public void UpdateEmployee(string id, SaveEmployeeDto command, int? currentAccountId)
    {
        var validation = ValidateEmployee(command);
        if (validation != null) throw new ArgumentException(validation);

        if (_employees.Count == 0) GetAllEmployeesList();
        var cached = _employees.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("KhÃ´ng tÃ¬m tháº¥y nhÃ¢n viÃªn.");

        int? accountId = cached.AccountId;
        if (accountId.HasValue)
        {
            if (_accountDao.ExistsUserNameOrEmail(command.UserName ?? cached.UserName, command.Email ?? cached.Email, accountId.Value))
                throw new InvalidOperationException("TÃªn Ä‘Äƒng nháº­p hoáº·c email Ä‘Ã£ Ä‘Æ°á»£c sá»­ dá»¥ng.");

            string newHash = !string.IsNullOrWhiteSpace(command.Password)
                ? passwordHasher.Hash(command.UserName ?? cached.UserName, command.Password)
                : null;

            var roleId = _accountDao.GetRoleIdByName(command.RoleName);
            _accountDao.UpdateAccount(accountId.Value, command.UserName ?? cached.UserName, command.Email ?? cached.Email, newHash, command.AccountLoginStatus ?? cached.LoginStatus, roleId);
        }
        else if (HasAccount(command.UserName, command.Email, command.Password))
        {
            var accountError = ValidateNewAccount(command.UserName, command.Email, command.Password);
            if (accountError != null) throw new InvalidOperationException(accountError);

            var roleId = _accountDao.GetRoleIdByName(command.RoleName);
            var hash = passwordHasher.Hash(command.UserName!.Trim(), command.Password!);
            accountId = _accountDao.CreateAccount(command.UserName.Trim(), command.Email!.Trim(), hash, roleId ?? 1, command.AccountLoginStatus ?? "Active");
        }

        _employeeDao.UpdateEmployee(id, command, accountId);

        cached.LastName = command.LastName.Trim();
        cached.FirstName = command.FirstName.Trim();
        cached.BirthDate = command.BirthDate;
        cached.AvatarPath = command.AvatarPath;
        cached.Address = command.Address?.Trim() ?? "";
        cached.AccountStatus = command.AccountStatus;
        cached.BaseSalary = command.BaseSalary;
        cached.RoleName = command.RoleName;
        cached.AccountId = accountId;
        if (command.UserName != null) cached.UserName = command.UserName.Trim();
        if (command.Email != null) cached.Email = command.Email.Trim();
        if (command.AccountLoginStatus != null) cached.LoginStatus = command.AccountLoginStatus;
    }

    public void DeleteEmployee(string id, int? currentAccountId)
    {
        if (_employees.Count == 0) GetAllEmployeesList();
        var cached = _employees.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("KhÃ´ng tÃ¬m tháº¥y nhÃ¢n viÃªn.");

        if (cached.AccountId.HasValue && cached.AccountId == currentAccountId)
            throw new InvalidOperationException("KhÃ´ng thá»ƒ tá»± xÃ³a tÃ i khoáº£n cá»§a chÃ­nh mÃ¬nh.");

        if (_employeeDao.EmployeeHasTransactions(id))
            throw new InvalidOperationException("NhÃ¢n viÃªn Ä‘Ã£ tá»«ng láº­p hÃ³a Ä‘Æ¡n bÃ¡n hÃ ng; khÃ´ng thá»ƒ xÃ³a há»“ sÆ¡.");

        _employeeDao.DeleteEmployee(id, cached.AccountId);
        _employees.RemoveAll(x => x.Id == id);
    }

    /// <summary>
    /// TÃ¬m kiáº¿m nÃ¢ng cao danh sÃ¡ch nhÃ¢n viÃªn trÃªn List trong RAM theo tá»« khÃ³a, tráº¡ng thÃ¡i nhÃ¢n sá»±, vai trÃ² vÃ  quyá»n Ä‘Äƒng nháº­p.
    /// </summary>
    public static List<ManagerEmployeeDto> SearchEmployeesAdvanced(
        List<ManagerEmployeeDto> source,
        string keyword = null,
        string employmentStatus = null,
        string roleName = null,
        string loginStatus = null)
    {
        var result = new List<ManagerEmployeeDto>();
        var kw = keyword?.Trim();

        foreach (var emp in source)
        {
            if (!string.IsNullOrWhiteSpace(kw))
            {
                bool matched =
                    emp.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    emp.LastName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    emp.FirstName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    $"{emp.LastName} {emp.FirstName}".Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    emp.Email.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    emp.UserName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    emp.RoleName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    emp.Address.Contains(kw, StringComparison.OrdinalIgnoreCase);
                if (!matched) continue;
            }

            if (!string.IsNullOrWhiteSpace(employmentStatus) &&
                !string.Equals(emp.AccountStatus, employmentStatus, StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrWhiteSpace(roleName) &&
                !string.Equals(emp.RoleName, roleName, StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrWhiteSpace(loginStatus) &&
                !string.Equals(emp.LoginStatus, loginStatus, StringComparison.OrdinalIgnoreCase))
                continue;

            result.Add(emp);
        }

        return result;
    }

    private static string ValidateEmployee(SaveEmployeeDto e)
    {
        if (string.IsNullOrWhiteSpace(e.LastName) || e.LastName.Trim().Length > 60)
            return "Há» Ä‘á»‡m khÃ´ng Ä‘Æ°á»£c Ä‘á»ƒ trá»‘ng hoáº·c vÆ°á»£t quÃ¡ 60 kÃ½ tá»±.";
        if (string.IsNullOrWhiteSpace(e.FirstName) || e.FirstName.Trim().Length > 40)
            return "TÃªn nhÃ¢n viÃªn khÃ´ng Ä‘Æ°á»£c Ä‘á»ƒ trá»‘ng hoáº·c vÆ°á»£t quÃ¡ 40 kÃ½ tá»±.";
        if (e.BaseSalary < 0 || e.BaseSalary > 999_999_999)
            return "LÆ°Æ¡ng cÆ¡ báº£n khÃ´ng há»£p lá»‡.";
        if (string.IsNullOrWhiteSpace(e.AccountStatus))
            return "Tráº¡ng thÃ¡i nhÃ¢n sá»± khÃ´ng há»£p lá»‡.";
        if (string.IsNullOrWhiteSpace(e.RoleName))
            return "Cáº§n chá»n vai trÃ² nhÃ¢n viÃªn.";
        return null;
    }

    private static bool HasAccount(string u, string e, string p) =>
        !string.IsNullOrWhiteSpace(u) || !string.IsNullOrWhiteSpace(e) || !string.IsNullOrWhiteSpace(p);

    private string ValidateNewAccount(string u, string e, string p)
    {
        if (string.IsNullOrWhiteSpace(u) || u.Trim().Length < 3 || u.Trim().Length > 50)
            return "TÃªn Ä‘Äƒng nháº­p cáº§n tá»« 3 Ä‘áº¿n 50 kÃ½ tá»±.";
        if (string.IsNullOrWhiteSpace(e) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(e.Trim()))
            return "Email khÃ´ng há»£p lá»‡.";
        if (string.IsNullOrWhiteSpace(p) || p.Length < 6)
            return "Máº­t kháº©u tá»‘i thiá»ƒu 6 kÃ½ tá»±.";
        if (_accountDao.ExistsUserNameOrEmail(u.Trim(), e.Trim()))
            return "TÃªn Ä‘Äƒng nháº­p hoáº·c email Ä‘Ã£ Ä‘Æ°á»£c sá»­ dá»¥ng.";
        return null;
    }
}
