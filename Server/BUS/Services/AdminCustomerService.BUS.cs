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
            if (!roleId.HasValue) throw new InvalidOperationException("KhÃ´ng tÃ¬m tháº¥y vai trÃ² KhÃ¡ch hÃ ng.");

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
        if (cached == null) throw new KeyNotFoundException("KhÃ´ng tÃ¬m tháº¥y khÃ¡ch hÃ ng.");

        int? accountId = cached.AccountId;
        if (accountId.HasValue)
        {
            if (_accountDao.ExistsUserNameOrEmail(command.UserName ?? cached.UserName, command.Email ?? cached.Email, accountId.Value))
                throw new InvalidOperationException("TÃªn Ä‘Äƒng nháº­p hoáº·c email Ä‘Ã£ Ä‘Æ°á»£c sá»­ dá»¥ng.");

            string newHash = !string.IsNullOrWhiteSpace(command.Password)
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
        if (cached == null) throw new KeyNotFoundException("KhÃ´ng tÃ¬m tháº¥y khÃ¡ch hÃ ng.");

        if (_customerDao.CustomerHasOrders(id))
            throw new InvalidOperationException("KhÃ¡ch hÃ ng Ä‘Ã£ cÃ³ giao dá»‹ch mua sÃ¡ch; khÃ´ng thá»ƒ xÃ³a há»“ sÆ¡.");

        _customerDao.DeleteCustomer(id, cached.AccountId);
        _customers.RemoveAll(x => x.Id == id);
    }

    /// <summary>
    /// TÃ¬m kiáº¿m nÃ¢ng cao danh sÃ¡ch khÃ¡ch hÃ ng trÃªn List trong RAM theo tá»« khÃ³a, tráº¡ng thÃ¡i tÃ i khoáº£n vÃ  tÃ¬nh tráº¡ng cÃ³ tÃ i khoáº£n.
    /// </summary>
    public static List<ManagerCustomerDto> SearchCustomersAdvanced(
        List<ManagerCustomerDto> source,
        string keyword = null,
        string accountStatus = null,
        string hasAccountFilter = null)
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

    private static string ValidateCustomer(SaveCustomerDto c)
    {
        if (string.IsNullOrWhiteSpace(c.FullName) || c.FullName.Trim().Length < 2 || c.FullName.Trim().Length > 150)
            return "Há» tÃªn khÃ¡ch hÃ ng cáº§n tá»« 2 Ä‘áº¿n 150 kÃ½ tá»±.";
        if (c.PhoneNumber != null && c.PhoneNumber.Trim().Length > 20)
            return "Sá»‘ Ä‘iá»‡n thoáº¡i khÃ´ng há»£p lá»‡.";
        if (c.Address != null && c.Address.Trim().Length > 255)
            return "Äá»‹a chá»‰ khÃ´ng vÆ°á»£t quÃ¡ 255 kÃ½ tá»±.";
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
