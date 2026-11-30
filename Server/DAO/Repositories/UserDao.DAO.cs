using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

/// <summary>
/// Mặt tiền tương thích ngược cho các thao tác Người dùng & Tài khoản.
/// Các thao tác cụ thể đã được tách ra:
/// - EmployeeDao: Quản lý Nhân viên (bảng NV)
/// - CustomerDao: Quản lý Khách hàng (bảng KH)
/// - AccountDao: Quản lý Tài khoản & Phân quyền (bảng TaiKhoan, Quyen)
/// - CartDao: Quản lý Giỏ hàng (bảng GioHang)
/// - AuditLogDao: Quản lý Nhật ký (bảng NhatKyHoatDong)
/// </summary>
public class UserDao
{
    private readonly EmployeeDao _employeeDao = new();
    private readonly CustomerDao _customerDao = new();
    private readonly AccountDao _accountDao = new();
    private readonly CartDao _cartDao = new();
    private readonly AuditLogDao _auditLogDao = new();

    // 1. NHÂN VIÊN (Ủy quyền sang EmployeeDao)
    public List<ManagerEmployeeDto> GetAllEmployees() => _employeeDao.GetAllEmployees();
    public void InsertEmployee(SaveEmployeeDto dto, int? accountId) => _employeeDao.InsertEmployee(dto, accountId);
    public void UpdateEmployee(string id, SaveEmployeeDto dto, int? accountId) => _employeeDao.UpdateEmployee(id, dto, accountId);
    public void DeleteEmployee(string id, int? accountId) => _employeeDao.DeleteEmployee(id, accountId);
    public bool EmployeeHasTransactions(string id) => _employeeDao.EmployeeHasTransactions(id);

    // 2. KHÁCH HÀNG (Ủy quyền sang CustomerDao)
    public List<ManagerCustomerDto> GetAllCustomers() => _customerDao.GetAllCustomers();
    public void InsertCustomer(SaveCustomerDto dto, int? accountId) => _customerDao.InsertCustomer(dto, accountId);
    public void EnsureCustomerRecord(string id, string fullName, string? phoneNumber, string? shippingAddress) 
        => _customerDao.EnsureCustomerRecord(id, fullName, phoneNumber, shippingAddress);
    public void UpdateCustomer(string id, SaveCustomerDto dto, int? accountId) => _customerDao.UpdateCustomer(id, dto, accountId);
    public void DeleteCustomer(string id, int? accountId) => _customerDao.DeleteCustomer(id, accountId);
    public bool CustomerHasOrders(string id) => _customerDao.CustomerHasOrders(id);

    // 3. TÀI KHOẢN & BẢO MẬT (Ủy quyền sang AccountDao)
    public AuthenticatedAccountDto? FindAccount(string usernameOrEmail) => _accountDao.FindAccount(usernameOrEmail);
    public (int Id, string UserName, string Email, string PasswordHash, string Status, string RoleName, string? CustomerId, string? EmployeeId, string? EmployeeStatus)?
        FindFullAccount(string usernameOrEmail) => _accountDao.FindFullAccount(usernameOrEmail);
    public (int Id, string UserName, string Email, string PasswordHash, string Status, string RoleName, string? CustomerId, string? EmployeeId, string? EmployeeStatus)?
        FindAccountWithDetails(string usernameOrEmail) => _accountDao.FindAccountWithDetails(usernameOrEmail);
    public (int Id, string UserName, string Email, string Status, string RoleName, string? EmployeeStatus)?
        FindAccountById(int accountId) => _accountDao.FindAccountById(accountId);
    public (int Id, string UserName, string Email, string Status, string RoleName, string? EmployeeStatus)?
        FindAccountForTokenValidation(int accountId) => _accountDao.FindAccountForTokenValidation(accountId);
    public AccountProfileDto? FindCurrentUserProfile(int accountId) => _accountDao.FindCurrentUserProfile(accountId);
    public void UpdateCustomerProfile(int accountId, string fullName, string? phoneNumber, string? address) 
        => _accountDao.UpdateCustomerProfile(accountId, fullName, phoneNumber, address);
    public bool ExistsUserNameOrEmail(string userName, string email, int? excludeId = null) 
        => _accountDao.ExistsUserNameOrEmail(userName, email, excludeId);
    public int? GetRoleIdByName(string roleName) => _accountDao.GetRoleIdByName(roleName);
    public int CountAccountsByRole(string roleName) => _accountDao.CountAccountsByRole(roleName);
    public int CreateAccount(string userName, string email, string passwordHash, int roleId, string status = "Active") 
        => _accountDao.CreateAccount(userName, email, passwordHash, roleId, status);
    public void UpdateAccount(int accountId, string userName, string email, string? passwordHash, string? status, int? roleId) 
        => _accountDao.UpdateAccount(accountId, userName, email, passwordHash, status, roleId);
    public List<StaffRoleOptionDto> GetAllRoles() => _accountDao.GetAllRoles();

    // 4. NHẬT KÝ HỆ THỐNG (Ủy quyền sang AuditLogDao)
    public List<ManagerAuditLogDto> GetAuditLogs(int take = 500) => _auditLogDao.GetAuditLogs(take);
    public void InsertAuditLog(AuditLogCommandDto log) => _auditLogDao.InsertAuditLog(log);

    // 5. GIỎ HÀNG (Ủy quyền sang CartDao)
    public List<(string BookId, string Title, string Author, decimal SalePrice, int AvailableStock, int Quantity, string? CoverImagePath)>
        GetCartItems(string customerId) => _cartDao.GetCartItems(customerId);
    public List<(string BookId, string Title, string Author, decimal SalePrice, int AvailableStock, int Quantity, string? CoverImagePath)>
        GetCustomerCart(string customerId) => _cartDao.GetCartItems(customerId);
    public void SetCartItem(string customerId, string bookId, int quantity) => _cartDao.SetCartItem(customerId, bookId, quantity);
    public void RemoveCartItem(string customerId, string bookId) => _cartDao.RemoveCartItem(customerId, bookId);
    public void ClearCart(string customerId) => _cartDao.ClearCart(customerId);
}
