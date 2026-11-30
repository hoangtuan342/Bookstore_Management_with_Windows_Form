using System;
using System.IO;
using NPOI.XWPF.UserModel;

namespace TrangSach.ComprehensiveTests;

public static class DocxGenerator
{
    public static void Generate50PercentDocx(string outputPath)
    {
        var rootDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        if (!Directory.Exists(Path.Combine(rootDir, "Server")))
        {
            rootDir = Directory.GetCurrentDirectory();
        }

        using var doc = new XWPFDocument();

        // 1. Tiêu đề lớn
        var titleP = doc.CreateParagraph();
        titleP.Alignment = ParagraphAlignment.CENTER;
        titleP.SpacingBefore = 200;
        titleP.SpacingAfter = 80;
        var rTitle = titleP.CreateRun();
        rTitle.IsBold = true;
        rTitle.FontSize = 22;
        rTitle.FontFamily = "Segoe UI";
        rTitle.SetColor("1E3A8A"); // Navy blue
        rTitle.SetText("TÀI LIỆU TOÀN BỘ MÃ NGUỒN CHẤM ĐIỂM - GÓI 50%");

        var subTitleP = doc.CreateParagraph();
        subTitleP.Alignment = ParagraphAlignment.CENTER;
        subTitleP.SpacingAfter = 200;
        var rSub = subTitleP.CreateRun();
        rSub.IsItalic = true;
        rSub.FontSize = 12.5;
        rSub.FontFamily = "Segoe UI";
        rSub.SetColor("4B5563");
        rSub.SetText("Hệ thống Quản lý Cửa hàng Sách - Trích Xuất Toàn Vẹn Mã Nguồn 3 Lớp (GUI - BUS - DAO)");

        // Thông tin dự án
        AddBullet(doc, "Dự án: Hệ Thống Quản Lý Cửa Hàng Sách (C# .NET 10 WinForms + SQL Server)");
        AddBullet(doc, "Mục tiêu chấm: Gói 50% Điểm (Toàn bộ mã nguồn CRUD các thực thể chính qua 3 tầng GUI - BUS - DAO)");
        AddBullet(doc, "Kiến trúc: Chuẩn Clean Architecture / Domain Separation (Mỗi thực thể là một file/lớp chuyên biệt)");
        AddBullet(doc, "Các thực thể: 1. Sách (Books) | 2. Khách hàng (Customers) | 3. Nhân viên (Employees) | 4. Hóa đơn (Orders) | 5. Khuyến mãi & Vouchers (Promotions)");
        AddBullet(doc, $"Thời gian trích xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");

        AddDivider(doc);

        // Hướng dẫn vấn đáp
        AddHeading1(doc, "I. HƯỚNG DẪN TRẢ LỜI VẤN ĐÁP KIẾN TRÚC 3 LỚP (3-TIER ARCHITECTURE)");
        AddParagraph(doc, "QUY TẮC LUỒNG DỮ LIỆU ĐỘC QUYỀN TRONG KIẾN TRÚC 3 LỚP CỦA HỆ THỐNG:");
        AddParagraph(doc, "1. Tầng Giao Diện (GUI - WinForms):\n" +
                          "   - Chỉ tiếp nhận sự kiện từ người dùng (Click nút, chọn hàng, nhập ô).\n" +
                          "   - Đóng gói input vào các đối tượng Command/DTO rồi gọi hàm tương ứng của Service tầng BUS.\n" +
                          "   - TUYỆT ĐỐI không chứa câu lệnh SQL (SELECT, INSERT, UPDATE, DELETE).");
        AddParagraph(doc, "2. Tầng Nghiệp Vụ (BUS - Business Logic Layer):\n" +
                          "   - Đóng vai trò 'bộ não' của hệ thống: Kiểm tra tính hợp lệ dữ liệu (Validation - độ dài, giá âm, định dạng SĐT...).\n" +
                          "   - Kiểm tra các ràng buộc kinh doanh (sách còn tồn kho không, voucher còn hạn không, khách đã mua hàng thì không cho xóa cứng...).\n" +
                          "   - Xử lý băm mật khẩu (SHA-256 / PBKDF2), tính toán tổng tiền, chiết khấu.\n" +
                          "   - Quản lý danh sách đối tượng trong RAM (List<T>) và gọi DAO để đồng bộ xuống Database.");
        AddParagraph(doc, "3. Tầng Truy Xuất Dữ Liệu (DAO - Data Access Layer):\n" +
                          "   - Chịu trách nhiệm duy nhất là kết nối và thực thi lệnh với SQL Server.\n" +
                          "   - Sử dụng DbConnection, SqlCommand, SqlDataReader, SqlTransaction.\n" +
                          "   - Đọc kết quả từ DB và map sang các DTO trả về cho BUS; tuyệt đối không chứa logic giao diện.");

        AddDivider(doc);

        // PHẦN 1: SÁCH
        AddHeading1(doc, "PHẦN 1: QUẢN LÝ SÁCH (BOOKS) - ĐẦY ĐỦ 3 TẦNG (GUI - BUS - DAO)");
        AddParagraph(doc, "Bao gồm toàn bộ mã nguồn thực tế quản lý sách: Hiển thị Grid danh mục, Thêm sách mới, Sửa thông tin sách, Ẩn/Hiện sách, Xóa sách và Kiểm tra ràng buộc giao dịch.");

        AddHeading2(doc, "1.1. Mã Nguồn Tầng Giao Diện (GUI) - Apps/Management/GUI/Forms/ManagementForm.Books.GUI.cs");
        AddExplanation(doc, "File xử lý gọi form nhập liệu EditDialog, thu thập dữ liệu và gọi sang Tầng BUS (_services.Manager.CreateBook / UpdateBook / HideBook / DeleteBook):");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Apps", "Management", "GUI", "Forms", "ManagementForm.Books.GUI.cs"));

        AddHeading2(doc, "1.2. Mã Nguồn Tầng Nghiệp Vụ (BUS) - Server/BUS/Services/AdminBookService.BUS.cs");
        AddExplanation(doc, "File toàn bộ logic nghiệp vụ quản lý sách: Kiểm tra dữ liệu đầu vào (Validate: tên sách, giá bán, trùng tác giả...), sinh mã ngẫu nhiên, kiểm tra ràng buộc giao dịch trước khi xóa, gọi DAO và cập nhật bộ nhớ RAM:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "BUS", "Services", "AdminBookService.BUS.cs"));

        AddHeading2(doc, "1.3. Mã Nguồn Tầng Truy Xuất Dữ Liệu (DAO) - Server/DAO/Repositories/BookDao.DAO.cs");
        AddExplanation(doc, "Lớp DAO chuyên biệt cho Sách: Thao tác bảng Sach, TacGiaSach trong SQL Server (GetAllBooks, GetBookForEdit, InsertBook, UpdateBook, SetBookVisibility, BookHasTransactions, DeleteBook):");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "DAO", "Repositories", "BookDao.DAO.cs"));

        AddDivider(doc);

        // PHẦN 2: KHÁCH HÀNG & NHÂN VIÊN
        AddHeading1(doc, "PHẦN 2: QUẢN LÝ KHÁCH HÀNG & NHÂN VIÊN (CUSTOMERS & EMPLOYEES) - 3 TẦNG");
        AddParagraph(doc, "Bao gồm toàn bộ mã nguồn quản lý hồ sơ Khách hàng và Nhân sự: Thêm mới, Sửa hồ sơ, Băm mật khẩu tài khoản đăng nhập, Phân quyền (Role), Khóa tài khoản, Xóa có kiểm tra ràng buộc.");

        AddHeading2(doc, "2.1. Mã Nguồn Tầng Giao Diện (GUI) - Apps/Management/GUI/Forms/ManagementForm.Records.GUI.cs (Các hàm Khách hàng & Nhân viên)");
        AddExplanation(doc, "Xử lý form tạo/sửa Khách hàng (EditCustomer, DeleteCustomer) và Nhân viên (EditEmployee, DeleteEmployee):");
        AddSourceCodeSnippet(doc, ExtractCodeSnippet(Path.Combine(rootDir, "Apps", "Management", "GUI", "Forms", "ManagementForm.Records.GUI.cs"), 1, 145));

        AddHeading2(doc, "2.2. Mã Nguồn Tầng Nghiệp Vụ Khách Hàng (BUS) - Server/BUS/Services/AdminCustomerService.BUS.cs");
        AddExplanation(doc, "Service chuyên biệt quản lý Khách hàng: Validate họ tên, SĐT, Email, tạo/cập nhật tài khoản, kiểm tra khách đã phát sinh đơn hàng chưa trước khi cho phép xóa:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "BUS", "Services", "AdminCustomerService.BUS.cs"));

        AddHeading2(doc, "2.3. Mã Nguồn Tầng Nghiệp Vụ Nhân Viên (BUS) - Server/BUS/Services/AdminEmployeeService.BUS.cs");
        AddExplanation(doc, "Service chuyên biệt quản lý Nhân viên: Validate ngày sinh, mức lương, phân quyền vai trò (Role), băm mật khẩu bảo mật, kiểm tra hóa đơn lập bởi nhân viên:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "BUS", "Services", "AdminEmployeeService.BUS.cs"));

        AddHeading2(doc, "2.4. Mã Nguồn Tầng Truy Xuất CSDL Khách Hàng (DAO) - Server/DAO/Repositories/CustomerDao.DAO.cs");
        AddExplanation(doc, "DAO chuyên biệt cho Khách hàng: Thao tác bảng KH trong SQL Server (GetAllCustomers, InsertCustomer, UpdateCustomer, DeleteCustomer, CustomerHasOrders):");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "DAO", "Repositories", "CustomerDao.DAO.cs"));

        AddHeading2(doc, "2.5. Mã Nguồn Tầng Truy Xuất CSDL Nhân Viên (DAO) - Server/DAO/Repositories/EmployeeDao.DAO.cs");
        AddExplanation(doc, "DAO chuyên biệt cho Nhân viên: Thao tác bảng NV trong SQL Server (GetAllEmployees, InsertEmployee, UpdateEmployee, DeleteEmployee, EmployeeHasTransactions):");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "DAO", "Repositories", "EmployeeDao.DAO.cs"));

        AddHeading2(doc, "2.6. Mã Nguồn Tầng Truy Xuất CSDL Tài Khoản & Bảo Mật (DAO) - Server/DAO/Repositories/AccountDao.DAO.cs");
        AddExplanation(doc, "DAO chuyên biệt cho Tài khoản: Thao tác bảng TaiKhoan, Quyen, xử lý xác thực và phân quyền:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "DAO", "Repositories", "AccountDao.DAO.cs"));

        AddDivider(doc);

        // PHẦN 3: ĐƠN HÀNG & HÓA ĐƠN
        AddHeading1(doc, "PHẦN 3: QUẢN LÝ ĐƠN HÀNG & HÓA ĐƠN BÁN HÀNG (ORDERS) - ĐẦY ĐỦ 3 TẦNG");
        AddParagraph(doc, "Bao gồm toàn bộ mã nguồn xử lý quy trình bán hàng: Kiểm tra tồn kho từng đầu sách, áp dụng khuyến mãi tự động, tạo hóa đơn với chi tiết mặt hàng, chuyển trạng thái đơn (Pending -> Confirmed -> Shipping -> Completed), hủy đơn và hoàn trả kho.");

        AddHeading2(doc, "3.1. Mã Nguồn Tầng Giao Diện (GUI) - Apps/Management/GUI/Forms/ManagementForm.OrdersInventory.GUI.cs");
        AddExplanation(doc, "Xử lý giao diện danh sách hóa đơn, đổi trạng thái thanh toán, xác nhận giao dịch chuyển khoản, và ràng buộc bảo vệ hóa đơn:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Apps", "Management", "GUI", "Forms", "ManagementForm.OrdersInventory.GUI.cs"));

        AddHeading2(doc, "3.2. Mã Nguồn Tầng Nghiệp Vụ (BUS) - Server/BUS/Services/AdminOrderService.BUS.cs (Toàn Bộ File)");
        AddExplanation(doc, "Kiểm tra số lượng tồn kho từng cuốn sách, tính chiết khấu khuyến mãi/voucher, tính tổng tiền, quản lý luồng trạng thái nghiêm ngặt:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "BUS", "Services", "AdminOrderService.BUS.cs"));

        AddHeading2(doc, "3.3. Mã Nguồn Tầng Truy Xuất CSDL (DAO) - Server/DAO/Repositories/OrderDao.DAO.cs (Các hàm Quản lý Đơn hàng)");
        AddExplanation(doc, "Thực thi lưu hóa đơn vào bảng HoaDon và ChiTietHoaDon bằng SqlTransaction, trừ kho hoặc hoàn kho khi hủy đơn:");
        AddSourceCodeSnippet(doc, ExtractCodeSnippet(Path.Combine(rootDir, "Server", "DAO", "Repositories", "OrderDao.DAO.cs"), 1, 180));

        AddDivider(doc);

        // PHẦN 4: KHUYẾN MÃI & VOUCHERS
        AddHeading1(doc, "PHẦN 4: QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI & VOUCHERS - 3 TẦNG");
        AddParagraph(doc, "Bao gồm toàn bộ mã nguồn thiết lập khuyến mãi theo đơn hàng / theo sách và tạo mã giảm giá (Vouchers):");

        AddHeading2(doc, "4.1. Mã Nguồn Tầng Nghiệp Vụ (BUS) - Server/BUS/Services/AdminPromotionService.BUS.cs & AdminVoucherService.BUS.cs");
        AddExplanation(doc, "Kiểm tra ngày áp dụng, phần trăm giảm giá hợp lệ (1-100%), giới hạn số lượt sử dụng:");
        AddSourceCodeFromFile(doc, Path.Combine(rootDir, "Server", "BUS", "Services", "AdminPromotionService.BUS.cs"));

        AddHeading2(doc, "4.2. Mã Nguồn Tầng Truy Xuất CSDL (DAO) - Server/DAO/Repositories/PromotionDao.DAO.cs (Các hàm Khuyến mãi)");
        AddExplanation(doc, "Truy vấn và cập nhật bảng KhuyenMai, ChiTietKhuyenMai, Voucher trong SQL Server:");
        AddSourceCodeSnippet(doc, ExtractCodeSnippet(Path.Combine(rootDir, "Server", "DAO", "Repositories", "PromotionDao.DAO.cs"), 1, 140));

        AddDivider(doc);

        // CÂU HỎI VẤN ĐÁP
        AddHeading1(doc, "PHẦN 5: TỔNG HỢP CÂU HỎI VẤN ĐÁP THƯỜNG GẶP KHI CHẤM BÀI GÓI 50%");
        
        AddQA(doc, 
            "Câu hỏi 1: Tại sao không được viết lệnh SQL (INSERT, SELECT...) trực tiếp trong Form GUI?", 
            "Trả lời: Nếu GUI viết SQL trực tiếp, vi phạm nguyên tắc Đơn trách nhiệm (Single Responsibility Principle) và Separation of Concerns. " +
            "Khi cần đổi cấu trúc CSDL hoặc đổi hệ quản trị (ví dụ từ SQL Server sang PostgreSQL), lập trình viên sẽ phải sửa toàn bộ code Form. " +
            "Hơn nữa, viết SQL trong GUI dễ phát sinh lỗ hổng SQL Injection và không tái sử dụng được code nghiệp vụ ở các giao diện khác (như Web hoặc Mobile).");

        AddQA(doc, 
            "Câu hỏi 2: Nghiệp vụ kiểm tra tồn kho khi bán sách nằm ở đâu trong dự án?", 
            "Trả lời: Nằm tại tầng BUS trong file 'AdminOrderService.BUS.cs' (hàm Create). Trước khi ghi nhận đơn, Service duyệt qua từng mặt hàng, " +
            "lấy số lượng tồn hiện tại từ DAO. Nếu tồn kho không đủ (Stock < Quantity), hệ thống ném ra ngoại lệ InvalidOperationException và chặn việc tạo đơn.");

        AddQA(doc, 
            "Câu hỏi 3: Làm thế nào để đảm bảo tính an toàn dữ liệu khi một đơn hàng bao gồm nhiều cuốn sách?", 
            "Trả lời: Tại tầng DAO (file OrderDao.DAO.cs), hệ thống sử dụng 'SqlTransaction' (BeginTransaction, Commit, Rollback). " +
            "Hóa đơn và toàn bộ danh sách các chi tiết hóa đơn (OrderLines) được lưu trong cùng 1 Transaction; nếu có bất kỳ lỗi nào xảy ra ở dòng thứ n, toàn bộ giao dịch sẽ tự động Rollback, không để lại dữ liệu rác.");

        AddQA(doc, 
            "Câu hỏi 4: Cơ chế mã hóa mật khẩu người dùng được xử lý như thế nào?", 
            "Trả lời: Tầng GUI nhận mật khẩu từ ô nhập liệu dạng chuỗi thô (plain text) và chuyển xuống BUS. " +
            "Tại BUS (AdminRecordsService), hệ thống gọi 'passwordHasher.Hash(username, password)' (sử dụng chuẩn băm SHA-256 kèm Salt). " +
            "Chuỗi băm an toàn sau đó mới được chuyển xuống DAO (UserDao) để lưu vào cột PasswordHash; CSDL tuyệt đối không lưu mật khẩu dạng thô.");

        AddQA(doc, 
            "Câu hỏi 5: Dự án phân chia DAO và BUS theo hướng tiếp cận nào để tránh file quá dài (God Class)?", 
            "Trả lời: Dự án áp dụng nguyên tắc Đơn trách nhiệm (SRP - Clean Architecture): Mỗi thực thể quản lý một lớp riêng biệt:\n" +
            "  - DAO: Tách thành BookDao, CategoryDao, AuthorDao, PublisherDao, CustomerDao, EmployeeDao, AccountDao, CartDao, AuditLogDao.\n" +
            "  - BUS: Tách thành AdminBookService, AdminCustomerService, AdminEmployeeService, AdminMetadataService, AdminOrderService, AdminPromotionService.\n" +
            "Các lớp Facade như BookStoreDao hay AdminRecordsService chỉ đóng vai trò ủy quyền (Delegation) để bảo đảm tương thích ngược cho giao diện và API.");

        // Lưu file Word
        try
        {
            using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            doc.Write(fs);
        }
        catch (IOException)
        {
            // Nếu file đang bị mở bởi Word, fallback sang tên file mới _v2.docx
            string dir = Path.GetDirectoryName(outputPath)!;
            string name = Path.GetFileNameWithoutExtension(outputPath);
            string ext = Path.GetExtension(outputPath);
            string fallbackPath = Path.Combine(dir, $"{name}_v2{ext}");
            using var fs = new FileStream(fallbackPath, FileMode.Create, FileAccess.Write);
            doc.Write(fs);
            Console.WriteLine($"[!] File gốc bị khóa bởi tiến trình khác, đã lưu sang: {fallbackPath}");
        }
    }

    private static void AddHeading1(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 240;
        p.SpacingAfter = 80;
        var r = p.CreateRun();
        r.IsBold = true;
        r.FontSize = 14;
        r.FontFamily = "Segoe UI";
        r.SetColor("0369A1"); // Sky dark blue
        r.SetText(text);
    }

    private static void AddHeading2(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 160;
        p.SpacingAfter = 60;
        var r = p.CreateRun();
        r.IsBold = true;
        r.FontSize = 12;
        r.FontFamily = "Segoe UI";
        r.SetColor("047857"); // Emerald green
        r.SetText(text);
    }

    private static void AddParagraph(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 40;
        p.SpacingAfter = 60;
        var r = p.CreateRun();
        r.FontSize = 10.5;
        r.FontFamily = "Segoe UI";
        r.SetColor("1F2937");
        r.SetText(text);
    }

    private static void AddBullet(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 20;
        p.SpacingAfter = 20;
        var r = p.CreateRun();
        r.FontSize = 10.5;
        r.FontFamily = "Segoe UI";
        r.SetColor("1F2937");
        r.SetText("•  " + text);
    }

    private static void AddExplanation(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 60;
        p.SpacingAfter = 40;
        var r = p.CreateRun();
        r.IsItalic = true;
        r.FontSize = 10;
        r.FontFamily = "Segoe UI";
        r.SetColor("4B5563");
        r.SetText(text);
    }

    private static void AddDivider(XWPFDocument doc)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 120;
        p.SpacingAfter = 120;
        var r = p.CreateRun();
        r.SetColor("9CA3AF");
        r.SetText("═════════════════════════════════════════════════════════════════════════════════");
    }

    private static void AddQA(XWPFDocument doc, string question, string answer)
    {
        var pQ = doc.CreateParagraph();
        pQ.SpacingBefore = 140;
        pQ.SpacingAfter = 40;
        var rQ = pQ.CreateRun();
        rQ.IsBold = true;
        rQ.FontSize = 11;
        rQ.FontFamily = "Segoe UI";
        rQ.SetColor("9A3412"); // Amber/Rust
        rQ.SetText(question);

        var pA = doc.CreateParagraph();
        pA.SpacingAfter = 100;
        var rA = pA.CreateRun();
        rA.FontSize = 10;
        rA.FontFamily = "Segoe UI";
        rA.SetColor("1F2937");
        rA.SetText(answer);
    }

    private static void AddSourceCodeFromFile(XWPFDocument doc, string filePath)
    {
        if (!File.Exists(filePath))
        {
            AddParagraph(doc, $"[Không tìm thấy tệp: {filePath}]");
            return;
        }

        var code = File.ReadAllText(filePath);
        AddCodeBlock(doc, code);
    }

    private static void AddSourceCodeSnippet(XWPFDocument doc, string snippet)
    {
        AddCodeBlock(doc, snippet);
    }

    private static string ExtractCodeSnippet(string filePath, int startLine, int endLine)
    {
        if (!File.Exists(filePath)) return $"[Không tìm thấy tệp: {filePath}]";
        var lines = File.ReadAllLines(filePath);
        if (lines.Length == 0) return string.Empty;

        int actualStart = Math.Clamp(startLine - 1, 0, lines.Length - 1);
        int actualEnd = Math.Clamp(endLine - 1, 0, lines.Length - 1);
        if (actualEnd < actualStart) return string.Empty;

        int count = actualEnd - actualStart + 1;
        var subLines = new string[count];
        Array.Copy(lines, actualStart, subLines, 0, count);
        return string.Join(Environment.NewLine, subLines);
    }

    private static void AddCodeBlock(XWPFDocument doc, string code)
    {
        var lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        foreach (var line in lines)
        {
            var p = doc.CreateParagraph();
            p.SpacingBefore = 0;
            p.SpacingAfter = 0;
            
            // Giữ nguyên khoảng thụt đầu dòng (indentation)
            string displayLine = line;
            if (string.IsNullOrEmpty(displayLine))
            {
                // Dòng trống để giữ ngắt đoạn code tự nhiên
                displayLine = " ";
            }

            var r = p.CreateRun();
            r.FontFamily = "Consolas";
            r.FontSize = 9.5;
            r.SetColor("0F172A");
            r.SetText(displayLine);
        }

        // Khoảng cách sau cả khối code
        var spacingP = doc.CreateParagraph();
        spacingP.SpacingBefore = 0;
        spacingP.SpacingAfter = 80;
    }
}
