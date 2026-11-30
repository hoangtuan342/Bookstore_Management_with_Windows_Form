using System.Collections.Generic;
using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;

namespace TrangSach.BUS
{
    /// <summary>
    /// Facade tương thích ngược cho quản lý danh mục và thông tin nhân sự/khách hàng.
    /// Đã được phân rã chuyên biệt thành:
    /// - AdminCustomerService: Quản lý khách hàng
    /// - AdminEmployeeService: Quản lý nhân viên & phân quyền
    /// - AdminMetadataService: Quản lý thể loại, tác giả, nhà xuất bản
    /// </summary>
    public class AdminRecordsService
    {
        private readonly AdminCustomerService _customerService;
        private readonly AdminEmployeeService _employeeService;
        private readonly AdminMetadataService _metadataService;

        public AdminRecordsService() : this(new AdminCustomerService(), new AdminEmployeeService(), new AdminMetadataService()) { }

        public AdminRecordsService(AdminCustomerService customerService, AdminEmployeeService employeeService, AdminMetadataService metadataService)
        {
            _customerService = customerService;
            _employeeService = employeeService;
            _metadataService = metadataService;
        }

        public AdminRecordsService(BookStoreDao dao, IPasswordHashingService passwordHasher)
        {
            _customerService = new AdminCustomerService(dao, passwordHasher);
            _employeeService = new AdminEmployeeService(dao, passwordHasher);
            _metadataService = new AdminMetadataService(dao);
        }

        // ==========================================
        // 1. CACHE GETTERS
        // ==========================================
        public List<ManagerCategoryDto> GetCategories() => _metadataService.GetCategories();
        public List<ManagerAuthorDto> GetAuthors() => _metadataService.GetAuthors();
        public List<ManagerPublisherDto> GetPublishers() => _metadataService.GetPublishers();
        public List<ManagerCustomerDto> GetCustomers() => _customerService.GetCustomers();
        public List<ManagerEmployeeDto> GetEmployees() => _employeeService.GetEmployees();
        public List<StaffRoleOptionDto> GetEmployeeRoles() => _employeeService.GetEmployeeRoles();

        // ==========================================
        // 2. SYNCHRONOUS LISTS
        // ==========================================
        public List<ManagerCategoryDto> GetAllCategoriesList() => _metadataService.GetAllCategoriesList();
        public List<ManagerAuthorDto> GetAllAuthorsList() => _metadataService.GetAllAuthorsList();
        public List<ManagerPublisherDto> GetAllPublishersList() => _metadataService.GetAllPublishersList();
        public List<ManagerCustomerDto> GetAllCustomersList() => _customerService.GetAllCustomersList();
        public List<ManagerEmployeeDto> GetAllEmployeesList() => _employeeService.GetAllEmployeesList();
        public List<StaffRoleOptionDto> GetAllEmployeeRolesList() => _employeeService.GetAllEmployeeRolesList();

        // ==========================================
        // 3. THỂ LOẠI (CATEGORY)
        // ==========================================
        public string CreateCategory(SaveCategoryDto command) => _metadataService.CreateCategory(command);
        public void UpdateCategory(string id, SaveCategoryDto command) => _metadataService.UpdateCategory(id, command);
        public void DeleteCategory(string id) => _metadataService.DeleteCategory(id);

        // ==========================================
        // 4. TÁC GIẢ (AUTHOR)
        // ==========================================
        public int CreateAuthor(SaveAuthorDto command) => _metadataService.CreateAuthor(command);
        public void UpdateAuthor(int id, SaveAuthorDto command) => _metadataService.UpdateAuthor(id, command);
        public void DeleteAuthor(int id) => _metadataService.DeleteAuthor(id);

        // ==========================================
        // 5. NHÀ XUẤT BẢN (PUBLISHER)
        // ==========================================
        public int CreatePublisher(SavePublisherDto command) => _metadataService.CreatePublisher(command);
        public void UpdatePublisher(int id, SavePublisherDto command) => _metadataService.UpdatePublisher(id, command);
        public void DeletePublisher(int id) => _metadataService.DeletePublisher(id);

        // ==========================================
        // 6. KHÁCH HÀNG (CUSTOMER)
        // ==========================================
        public string CreateCustomer(SaveCustomerDto command) => _customerService.CreateCustomer(command);
        public void UpdateCustomer(string id, SaveCustomerDto command) => _customerService.UpdateCustomer(id, command);
        public void DeleteCustomer(string id) => _customerService.DeleteCustomer(id);

        // ==========================================
        // 7. NHÂN VIÊN (EMPLOYEE)
        // ==========================================
        public string CreateEmployee(SaveEmployeeDto command) => _employeeService.CreateEmployee(command);
        public void UpdateEmployee(string id, SaveEmployeeDto command, int? currentAccountId) 
            => _employeeService.UpdateEmployee(id, command, currentAccountId);
        public void DeleteEmployee(string id, int? currentAccountId) 
            => _employeeService.DeleteEmployee(id, currentAccountId);
    }
}
