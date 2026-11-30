namespace TrangSach.DAO;

/// <summary>
/// Lớp tổng hợp DAO theo kiến trúc 3 tầng (GUI - BUS - DAO).
/// Chỉ là container chứa các DAO cụ thể; không giữ trạng thái kết nối.
/// </summary>
public class BookStoreDao : IDisposable
{
    // Các DAO chuyên biệt theo đối tượng (Domain-driven)
    public BookDao Books { get; } = new();
    public CategoryDao Categories { get; } = new();
    public AuthorDao Authors { get; } = new();
    public PublisherDao Publishers { get; } = new();
    public EmployeeDao Employees { get; } = new();
    public CustomerDao Customers { get; } = new();
    public AccountDao Accounts { get; } = new();
    public CartDao Carts { get; } = new();
    public AuditLogDao AuditLogs { get; } = new();
    public ParameterDao Parameters { get; } = new();

    // Các DAO tổng hợp tương thích ngược
    public CatalogDao Catalog { get; } = new();
    public InventoryDao Inventory { get; } = new();
    public OrderDao Orders { get; } = new();
    public UserDao Users { get; } = new();
    public PromotionDao Promotions { get; } = new();
    public ReportDao Reports { get; } = new();

    public static string ConnectionCaption => DbConnection.ConnectionCaption;

    /// <summary>Kiểm tra kết nối SQL Server khi khởi động.</summary>
    public static void Initialize() => DbConnection.TestConnection();

    public static BookStoreDao Create() => new();

    public void Dispose() { }
}
