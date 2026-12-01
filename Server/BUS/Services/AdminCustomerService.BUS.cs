using System.Security.Cryptography;
using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;

namespace TrangSach.BUS;

public class AdminCustomerService
{
    private readonly CustomerDao _customerDao;
    private readonly AccountDao _accountDao;
    private readonly IPasswordHashingService passwordHasher;
    private List<ManagerCustomerDto> _customers = new();

    public AdminCustomerService() : this(new CustomerDao(), new AccountDao(), new PasswordHashingService()) { }

    public AdminCustomerService(CustomerDao customerDao, AccountDao accountDao, IPasswordHashingService passwordHasher)
    {
        _customerDao = customerDao;
        _accountDao = accountDao;
        this.passwordHasher = passwordHasher;
    }

    public AdminCustomerService(BookStoreDao dao, IPasswordHashingService passwordHasher)
        : this(dao.Customers, dao.Accounts, passwordHasher) { }

    public List<ManagerCustomerDto> GetCustomers() => _customers;

    public List<ManagerCustomerDto> GetAllCustomersList()
    {
        if (_customers.Count == 0) _customers = _customerDao.GetAllCustomers();
        return _customers;
    }

    public string CreateCustomer(SaveCustomerDto command)
    {
        var validation = ValidateCustomer(command);
        if (validation != null) throw new ArgumentException(validation);

        int? accountId = null;
        if (HasAccount(command.UserName, command.Email, command.Password))
        {
            var accountError = ValidateNewAccount(command.UserName, command.Email, command.Password);
            if (accountError != null) throw new InvalidOperationException(accountError);

            var roleId = _accountDao.GetRoleIdByName("Customer");
            if (!roleId.HasValue) throw new InvalidOperationException("Không tìm thấy vai trò Khách hàng.");

            var hash = passwordHasher.Hash(command.UserName!.Trim(), command.Password!);
            accountId = _accountDao.CreateAccount(command.UserName.Trim(), command.Email!.Trim(), hash, roleId.Value, command.AccountStatus ?? "Active");
        }

        var id = !string.IsNullOrWhiteSpace(command.Id) ? command.Id.Trim() : $"KH{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}";
        command.Id = id;
        _customerDao.InsertCustomer(command, accountId);

        _customers.Add(new ManagerCustomerDto(
            id, command.FullName.Trim(), command.BirthDate, command.PhoneNumber?.Trim() ?? "", command.Address?.Trim() ?? "",
            accountId, command.UserName?.Trim() ?? "", command.Email?.Trim() ?? "", command.AccountStatus ?? "Active"));

        return id;
    }

    public void UpdateCustomer(string id, SaveCustomerDto command)
    {
        var validation = ValidateCustomer(command);
        if (validation != null) throw new ArgumentException(validation);

        if (_customers.Count == 0) GetAllCustomersList();
        var cached = _customers.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy khách hàng.");

        int? accountId = cached.AccountId;
        if (accountId.HasValue)
        {
            if (_accountDao.ExistsUserNameOrEmail(command.UserName ?? cached.UserName, command.Email ?? cached.Email, accountId.Value))
                throw new InvalidOperationException("Tên đăng nhập hoặc email đã được sử dụng.");

            string? newHash = !string.IsNullOrWhiteSpace(command.Password)
                ? passwordHasher.Hash(command.UserName ?? cached.UserName, command.Password)
                : null;

            _accountDao.UpdateAccount(accountId.Value, command.UserName ?? cached.UserName, command.Email ?? cached.Email, newHash, command.AccountStatus ?? cached.AccountStatus, null);
        }
        else if (HasAccount(command.UserName, command.Email, command.Password))
        {
            var accountError = ValidateNewAccount(command.UserName, command.Email, command.Password);
            if (accountError != null) throw new InvalidOperationException(accountError);

            var roleId = _accountDao.GetRoleIdByName("Customer");
            var hash = passwordHasher.Hash(command.UserName!.Trim(), command.Password!);
            accountId = _accountDao.CreateAccount(command.UserName.Trim(), command.Email!.Trim(), hash, roleId ?? 2, command.AccountStatus ?? "Active");
        }

        _customerDao.UpdateCustomer(id, command, accountId);

        cached.FullName = command.FullName.Trim();
        cached.BirthDate = command.BirthDate;
        cached.PhoneNumber = command.PhoneNumber?.Trim() ?? "";
        cached.Address = command.Address?.Trim() ?? "";
        cached.AccountId = accountId;
        if (command.UserName != null) cached.UserName = command.UserName.Trim();
        if (command.Email != null) cached.Email = command.Email.Trim();
        if (command.AccountStatus != null) cached.AccountStatus = command.AccountStatus;
    }

    public void DeleteCustomer(string id)
    {
        if (_customers.Count == 0) GetAllCustomersList();
        var cached = _customers.FirstOrDefault(x => x.Id == id);
        if (cached == null) throw new KeyNotFoundException("Không tìm thấy khách hàng.");

        if (_customerDao.CustomerHasOrders(id))
            throw new InvalidOperationException("Khách hàng đã có giao dịch mua sách; không thể xóa hồ sơ.");

        _customerDao.DeleteCustomer(id, cached.AccountId);
        _customers.RemoveAll(x => x.Id == id);
    }

    /// <summary>
    /// Tìm kiếm nâng cao danh sách khách hàng trên List trong RAM theo từ khóa, trạng thái tài khoản và tình trạng có tài khoản.
    /// </summary>
    public static List<ManagerCustomerDto> SearchCustomersAdvanced(
        List<ManagerCustomerDto> source,
        string? keyword = null,
        string? accountStatus = null,
        string? hasAccountFilter = null)
    {
        var result = new List<ManagerCustomerDto>();
        var kw = keyword?.Trim();

        foreach (var customer in source)
        {
            if (!string.IsNullOrWhiteSpace(kw))
            {
                bool matched =
                    customer.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    customer.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    customer.PhoneNumber.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    customer.Email.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    customer.Address.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    customer.UserName.Contains(kw, StringComparison.OrdinalIgnoreCase);
                if (!matched) continue;
            }

            if (!string.IsNullOrWhiteSpace(accountStatus) &&
                !string.Equals(customer.AccountStatus, accountStatus, StringComparison.OrdinalIgnoreCase))
                continue;

            if (hasAccountFilter == "yes" && customer.AccountId is null) continue;
            if (hasAccountFilter == "no" && customer.AccountId is not null) continue;

            result.Add(customer);
        }

        return result;
    }

    private static string? ValidateCustomer(SaveCustomerDto c)
    {
        if (string.IsNullOrWhiteSpace(c.FullName) || c.FullName.Trim().Length < 2 || c.FullName.Trim().Length > 150)
            return "Họ tên khách hàng cần từ 2 đến 150 ký tự.";
        if (c.PhoneNumber != null && c.PhoneNumber.Trim().Length > 20)
            return "Số điện thoại không hợp lệ.";
        if (c.Address != null && c.Address.Trim().Length > 255)
            return "Địa chỉ không vượt quá 255 ký tự.";
        return null;
    }

    private static bool HasAccount(string? u, string? e, string? p) =>
        !string.IsNullOrWhiteSpace(u) || !string.IsNullOrWhiteSpace(e) || !string.IsNullOrWhiteSpace(p);

    private string? ValidateNewAccount(string? u, string? e, string? p)
    {
        if (string.IsNullOrWhiteSpace(u) || u.Trim().Length < 3 || u.Trim().Length > 50)
            return "Tên đăng nhập cần từ 3 đến 50 ký tự.";
        if (string.IsNullOrWhiteSpace(e) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(e.Trim()))
            return "Email không hợp lệ.";
        if (string.IsNullOrWhiteSpace(p) || p.Length < 6)
            return "Mật khẩu tối thiểu 6 ký tự.";
        if (_accountDao.ExistsUserNameOrEmail(u.Trim(), e.Trim()))
            return "Tên đăng nhập hoặc email đã được sử dụng.";
        return null;
    }
}
