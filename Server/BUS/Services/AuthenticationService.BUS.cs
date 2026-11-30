using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;

namespace TrangSach.BUS
{
    public class AuthenticationService
    {
        private readonly AccountDao _accountDao;
        private readonly CustomerDao _customerDao;
        private readonly EmployeeDao _employeeDao;
        private readonly IPasswordHashingService passwordHasher;

        public AuthenticationService() : this(new AccountDao(), new CustomerDao(), new EmployeeDao(), new PasswordHashingService()) { }

        public AuthenticationService(AccountDao accountDao, CustomerDao customerDao, EmployeeDao employeeDao, IPasswordHashingService passwordHasher)
        {
            _accountDao = accountDao;
            _customerDao = customerDao;
            _employeeDao = employeeDao;
            this.passwordHasher = passwordHasher;
        }

        public AuthenticationService(UserDao userDao, IPasswordHashingService passwordHasher) 
            : this(new AccountDao(), new CustomerDao(), new EmployeeDao(), passwordHasher) { }

        public AuthenticationService(BookStoreDao dao, IPasswordHashingService passwordHasher) 
            : this(dao.Accounts, dao.Customers, dao.Employees, passwordHasher) { }

        public AuthenticatedAccountDto Register(RegisterAccountCommandDto command)
        {
            var userName = command.UserName.Trim();
            var email = command.Email.Trim();
            if (userName.Length < 3 || userName.Length > 80 || command.Password.Length < 8 || command.Password.Length > 100
                || command.FullName.Trim().Length < 2 || command.FullName.Trim().Length > 180 || !new EmailAddressAttribute().IsValid(email))
            {
                throw new ArgumentException("Tên đăng nhập, email, họ tên hoặc mật khẩu không hợp lệ.");
            }

            if (_accountDao.ExistsUserNameOrEmail(userName, email, null))
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc email đã được sử dụng.");
            }

            var roleId = _accountDao.GetRoleIdByName("Customer");
            if (!roleId.HasValue) throw new InvalidOperationException("Vai trò người dùng không tồn tại.");

            var passwordHash = passwordHasher.Hash(userName, command.Password);
            var accountId = _accountDao.CreateAccount(userName, email, passwordHash, roleId.Value, "Active");

            var customerId = $"KH{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}";
            _customerDao.InsertCustomer(new SaveCustomerDto
            {
                Id = customerId,
                FullName = command.FullName.Trim(),
                PhoneNumber = command.PhoneNumber?.Trim(),
                UserName = userName,
                Email = email
            }, accountId);

            return new AuthenticatedAccountDto(accountId, userName, email, "Customer", customerId);
        }

        public AuthenticatedAccountDto SetupFirstManager(RegisterAccountCommandDto command)
        {
            var userName = command.UserName.Trim();
            var email = command.Email.Trim();
            var fullName = command.FullName.Trim();
            if (userName.Length < 3 || userName.Length > 80 || command.Password.Length < 8 || command.Password.Length > 100
                || fullName.Length < 2 || fullName.Length > 180 || !new EmailAddressAttribute().IsValid(email))
            {
                throw new ArgumentException("Tên đăng nhập, email, họ tên hoặc mật khẩu không hợp lệ.");
            }

            if (_accountDao.CountAccountsByRole(StaffRoles.Manager) > 0)
            {
                throw new InvalidOperationException("Tài khoản quản lý ban đầu đã được tạo.");
            }

            if (_accountDao.ExistsUserNameOrEmail(userName, email, null))
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc email đã được sử dụng.");
            }

            var roleId = _accountDao.GetRoleIdByName(StaffRoles.Manager);
            if (!roleId.HasValue) throw new InvalidOperationException("Vai trò Quản lý không tồn tại.");

            var passwordHash = passwordHasher.Hash(userName, command.Password);
            var accountId = _accountDao.CreateAccount(userName, email, passwordHash, roleId.Value, "Active");

            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string lastName = string.Empty;
            string firstName = fullName;
            if (parts.Length > 1)
            {
                lastName = string.Join(' ', parts, 0, parts.Length - 1);
                firstName = parts[parts.Length - 1];
            }

            var employeeId = $"NV{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}";
            _employeeDao.InsertEmployee(new SaveEmployeeDto
            {
                Id = employeeId,
                LastName = lastName,
                FirstName = firstName,
                AccountStatus = "Active",
                BaseSalary = 0m,
                UserName = userName,
                Email = email,
                RoleName = StaffRoles.Manager
            }, accountId);

            return new AuthenticatedAccountDto(accountId, userName, email, StaffRoles.Manager, null);
        }

        public bool HasManagerAccount()
        {
            return _accountDao.CountAccountsByRole(StaffRoles.Manager) > 0;
        }

        public AuthenticatedAccountDto LoginCustomer(LoginCommandDto command)
        {
            return Login(command, StaffRoles.Customer);
        }

        public AuthenticatedAccountDto LoginEmployee(LoginCommandDto command)
        {
            var acc = _accountDao.FindAccountWithDetails(command.UserNameOrEmail.Trim());
            if (acc == null || acc.Value.Status != "Active"
                || (acc.Value.EmployeeStatus != null && acc.Value.EmployeeStatus != "Active")
                || !StaffPermissions.IsEmployeeRole(acc.Value.RoleName)
                || !passwordHasher.Verify(acc.Value.PasswordHash, command.Password))
            {
                throw new UnauthorizedAccessException("Thông tin đăng nhập không hợp lệ hoặc tài khoản không có quyền nhân viên.");
            }

            return new AuthenticatedAccountDto(acc.Value.Id, acc.Value.UserName, acc.Value.Email, acc.Value.RoleName, null);
        }

        public AccountProfileDto GetCurrentUser(int accountId)
        {
            var profile = _accountDao.FindCurrentUserProfile(accountId);
            if (profile == null)
            {
                throw new UnauthorizedAccessException("Không tìm thấy thông tin tài khoản hiện tại.");
            }
            return profile;
        }

        public AccountProfileDto UpdateCustomerProfile(int accountId, string fullName, string? phoneNumber, string? address)
        {
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length < 2)
            {
                throw new ArgumentException("Họ và tên không hợp lệ.");
            }

            _accountDao.UpdateCustomerProfile(accountId, fullName, phoneNumber, address);
            return GetCurrentUser(accountId);
        }

        public bool IsTokenValid(int accountId, string? tokenRole)
        {
            var acc = _accountDao.FindAccountForTokenValidation(accountId);
            return acc != null
                && acc.Value.Status == "Active"
                && (acc.Value.EmployeeStatus == null || acc.Value.EmployeeStatus == "Active")
                && string.Equals(acc.Value.RoleName, tokenRole, StringComparison.Ordinal);
        }

        private AuthenticatedAccountDto Login(LoginCommandDto command, string roleName)
        {
            var acc = _accountDao.FindAccountWithDetails(command.UserNameOrEmail.Trim());
            if (acc == null || acc.Value.Status != "Active"
                || acc.Value.RoleName != roleName
                || !passwordHasher.Verify(acc.Value.PasswordHash, command.Password))
            {
                throw new UnauthorizedAccessException("Thông tin đăng nhập không hợp lệ cho khu vực khách hàng.");
            }

            return new AuthenticatedAccountDto(acc.Value.Id, acc.Value.UserName, acc.Value.Email, acc.Value.RoleName, acc.Value.CustomerId);
        }
    }
}
