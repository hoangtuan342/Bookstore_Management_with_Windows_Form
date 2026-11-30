using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;
using TrangSach.BUS;
using TrangSach.DAO;

namespace TrangSach.Management.BUS;

/// <summary>WinForms-facing customer application service. All persistence and rules are delegated to BUS services.</summary>
public sealed class ManagementSessionService(IPasswordHashingService passwordHasher)
{
    public string? CustomerId { get; private set; }
    public string? Role { get; private set; }
    public int? AccountId { get; private set; }

    // Synchronous authentication methods
    public StoreApiResultDto Login(string userNameOrEmail, string password)
    {
        try
        {
            var acc = new AuthenticationService(new AccountDao(), new CustomerDao(), new EmployeeDao(), passwordHasher).LoginCustomer(new LoginCommandDto(userNameOrEmail, password));
            return SetSession(acc);
        }
        catch (Exception ex)
        {
            return new(false, ex.Message);
        }
    }

    public StoreApiResultDto AdminLogin(string userNameOrEmail, string password)
    {
        try
        {
            var acc = new AuthenticationService(new AccountDao(), new CustomerDao(), new EmployeeDao(), passwordHasher).LoginEmployee(new LoginCommandDto(userNameOrEmail, password));
            return SetSession(acc);
        }
        catch (Exception ex)
        {
            return new(false, ex.Message);
        }
    }

    public bool HasManagerAccount()
    {
        return new AuthenticationService(new AccountDao(), new CustomerDao(), new EmployeeDao(), passwordHasher).HasManagerAccount();
    }

    public StoreApiResultDto SetupFirstManager(RegisterAccountCommandDto command)
    {
        try
        {
            var acc = new AuthenticationService(new AccountDao(), new CustomerDao(), new EmployeeDao(), passwordHasher).SetupFirstManager(command);
            return SetSession(acc);
        }
        catch (Exception ex)
        {
            return new(false, ex.Message);
        }
    }

    private StoreApiResultDto SetSession(AuthenticatedAccountDto acc)
    {
        AccountId = acc.Id;
        CustomerId = acc.CustomerId;
        Role = acc.Role;
        return new(true, $"Xin chào {acc.UserName}!", Role);
    }

    public void SetExplicitSession(int accountId, string role)
    {
        AccountId = accountId;
        Role = role;
    }

    public void SignOut()
    {
        CustomerId = null;
        Role = null;
        AccountId = null;
    }
}
