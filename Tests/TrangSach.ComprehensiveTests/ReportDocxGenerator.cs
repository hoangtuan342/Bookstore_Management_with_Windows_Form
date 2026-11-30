using System;
using System.IO;
using NPOI.XWPF.UserModel;

namespace TrangSach.ComprehensiveTests;

/// <summary>
/// Trình tạo file Word Báo cáo đồ án môn học Lập trình C# theo chuẩn yêu cầu (Mục 14 trong PDF):
/// - Trang bìa chuẩn mẫu: Đồ án Lập trình C#, Tên đề tài, GVHD: Phùng Thái Thiên Trang, Tháng 12/2026.
/// - Font chữ Times New Roman, size 13 (tiêu đề to hơn), giãn dòng hợp lý dưới 20 trang, không mục lục.
/// - Đầy đủ 5 phần nội dung: Giới thiệu đề tài, Mô hình CSDL, Các chức năng chính (Đầu vào, đầu ra, công thức tính toán),
///   Hướng dẫn cài đặt 3 lớp GUI-BUS-DAO, Sản phẩm đồ án.
/// </summary>
public static class ReportDocxGenerator
{
    private const string FontName = "Times New Roman";

    public static void GenerateReportDocx(string outputPath)
    {
        using var doc = new XWPFDocument();

        // =========================================================================
        // TRANG BÌA (Cover Page)
        // =========================================================================
        AddCoverLine(doc, "BỘ GIÁO DỤC VÀ ĐÀO TẠO", 13, true, 0, 40);
        AddCoverLine(doc, "TRƯỜNG ĐẠI HỌC CÔNG THƯƠNG TP. HỒ CHÍ MINH", 14, true, 0, 40);
        AddCoverLine(doc, "KHOA CÔNG NGHỆ THÔNG TIN", 13, true, 0, 200);

        AddCoverLine(doc, "═══════════════════════════════════════", 12, false, 0, 300);

        AddCoverLine(doc, "BÁO CÁO ĐỒ ÁN MÔN HỌC", 16, true, 200, 80);
        AddCoverLine(doc, "LẬP TRÌNH C#", 22, true, 0, 150);

        AddCoverLine(doc, "ĐỀ TÀI:", 13, false, 100, 40);
        AddCoverLine(doc, "XÂY DỰNG HỆ THỐNG QUẢN LÝ CỬA HÀNG SÁCH", 18, true, 0, 60);
        AddCoverLine(doc, "THEO KIẾN TRÚC 3 LỚP (GUI - BUS - DAO)", 15, true, 0, 300);

        AddCoverLine(doc, "═══════════════════════════════════════", 12, false, 0, 400);

        // Khung thông tin giảng viên & sinh viên
        var pInfo = doc.CreateParagraph();
        pInfo.SpacingBefore = 200;
        pInfo.SpacingAfter = 600;
        pInfo.IndentationLeft = 1440 * 2; // Thụt lề trái 2 inch

        AddInfoRun(pInfo, "Giảng viên hướng dẫn: ", true);
        AddInfoRun(pInfo, "ThS. Phùng Thái Thiên Trang\n", false);
        AddInfoRun(pInfo, "Sinh viên thực hiện:   ", true);
        AddInfoRun(pInfo, "Nhóm Sinh Viên\n", false);
        AddInfoRun(pInfo, "Mã số sinh viên:       ", true);
        AddInfoRun(pInfo, "200121xxxx\n", false);
        AddInfoRun(pInfo, "Lớp học phần:          ", true);
        AddInfoRun(pInfo, "Lập trình C# (Thực hành)\n", false);

        AddCoverLine(doc, "Thành phố Hồ Chí Minh, Tháng 12/2026", 13, true, 400, 0);

        // Ngắt trang sang trang nội dung chính
        var pBreak = doc.CreateParagraph();
        pBreak.CreateRun().AddBreak(BreakType.PAGE);

        // =========================================================================
        // NỘI DUNG CHÍNH (MAIN CONTENT)
        // =========================================================================

        // PHẦN I
        AddHeading1(doc, "I. GIỚI THIỆU ĐỀ TÀI");
        AddParagraph(doc, "Trong thời đại chuyển đổi số hiện nay, việc quản lý kinh doanh bán lẻ truyền thống bằng sổ sách thủ công bộc lộ nhiều điểm yếu như: sai sót số liệu tồn kho, thất thoát doanh thu, tính toán chiết khấu chậm trễ và khó khăn trong việc lập báo cáo tài chính tổng hợp. Xuất phát từ nhu cầu thực tiễn đó, đồ án \"Xây dựng Hệ Thống Quản Lý Cửa Hàng Sách\" được nghiên cứu và hiện thực hóa bằng ngôn ngữ C# (.NET 10 WinForms) kết hợp cùng hệ quản trị cơ sở dữ liệu Microsoft SQL Server.");
        AddParagraph(doc, "Hệ thống đáp ứng trọn vẹn quy trình vận hành khép kín của một nhà sách hiện đại bao gồm: Quản lý danh mục sách và tác giả - nhà xuất bản; Quản lý hồ sơ đối tác (Nhà cung cấp, Khách hàng) và nhân sự nội bộ (Nhân viên, Phân quyền tài khoản); Quản lý nghiệp vụ Bán hàng - Lập hóa đơn; Quản lý nghiệp vụ Nhập kho - Lập phiếu nhập; Cấu hình chương trình Khuyến mãi - Voucher giảm giá; Bảng tham số hệ thống; và Hệ thống báo cáo thống kê đa chiều (theo ngày/tháng/quý/năm, ma trận nhân viên/khách hàng/sản phẩm theo 4 quý).");

        // PHẦN II
        AddHeading1(doc, "II. THIẾT KẾ MÔ HÌNH CƠ SỞ DỮ LIỆU");
        AddParagraph(doc, "Hệ thống cơ sở dữ liệu được chuẩn hóa ở dạng chuẩn 3NF (Third Normal Form) nhằm hạn chế tối đa dư thừa dữ liệu và đảm bảo tính toàn vẹn quan hệ giữa các thực thể.");
        AddParagraph(doc, "1. Nhóm Danh mục ấn phẩm:\n" +
                          "   • LoaiSach (MaLoai, TenLoai, MoTa): Danh mục thể loại sách.\n" +
                          "   • NhaXuatBan (MaNXB, TenNXB, DiaChi, DienThoai): Thông tin các đơn vị xuất bản.\n" +
                          "   • TacGia (MaTacGia, TenTacGia, TieuSu) & TacGiaSach (MaSach, MaTacGia): Quan hệ nhiều - nhiều giữa sách và các tác giả.\n" +
                          "   • Sach (MaSach, TenSach, DonGia, DonViTinh, SoLuongTon, MaLoai, MaNXB, Isbn, HinhAnh, TrangThai): Quản lý chi tiết từng đầu sách.");
        AddParagraph(doc, "2. Nhóm Đối tác & Nhân sự:\n" +
                          "   • NCC (MaNCC, TenNCC, DiaChi, DienThoai): Nhà cung cấp phục vụ nhập hàng.\n" +
                          "   • KH (MaKH, HoTen, SoDienThoai, DiaChi, NgaySinh, IDTaiKhoan): Hồ sơ khách hàng.\n" +
                          "   • NV (MaNV, HoLot, Ten, NS, DiaChi, LuongCB, TrangThaiTaiKhoan, IDTaiKhoan): Nhân viên cửa hàng.\n" +
                          "   • TaiKhoan (IDTaiKhoan, TenDangNhap, Email, MatKhauHash, IDVaiTro, TrangThai) & VaiTro (IDVaiTro, TenVaiTro): Xác thực và phân quyền tài khoản.");
        AddParagraph(doc, "3. Nhóm Nghiệp vụ giao dịch:\n" +
                          "   • HD (MaHD, NgayTao, TongTien, GiamGia, ThanhTien, PhuongThucTT, TrangThaiTT, TrangThaiDon, MaKH, MaNV, MaVoucher): Hóa đơn bán lẻ.\n" +
                          "   • CTHD (MaHD, MaSach, SoLuong, DonGia, ThanhTien): Chi tiết các mặt hàng trong hóa đơn (quan hệ 1-n).\n" +
                          "   • PNH (MaPNH, NgayNhap, TongTien, MaNCC, MaNV) & CTPNH (MaPNH, MaSach, SoLuong, DonGiaNhap, ThanhTien): Phiếu nhập kho từ nhà cung cấp (quan hệ 1-n).");
        AddParagraph(doc, "4. Nhóm Khuyến mãi, Tham số & Nhật ký:\n" +
                          "   • Voucher (MaVoucher, PhanTramGiam, NgayHetHan, SoLuongDungToiDa, SoLuongDaDung, TrangThai): Mã giảm giá đơn hàng.\n" +
                          "   • CTKM, KMTheoSach, KMTheoHD: Thiết lập chính sách khuyến mãi tự động.\n" +
                          "   • ThamSo (TenThamSo, GiaTri, MoTa, NgayCapNhat): Quản lý các tham số cấu hình chung của cửa hàng (VAT, Tồn tối thiểu, Tuổi nhân viên, Chiết khấu tối đa).\n" +
                          "   • SystemAuditLog: Ghi vết toàn bộ hành vi tác động hệ thống.");

        // PHẦN III
        AddHeading1(doc, "III. CÁC CHỨC NĂNG CHÍNH VÀ CÔNG THỨC TÍNH TOÁN");

        AddHeading2(doc, "1. Chức năng Quản lý Bán hàng & Lập hóa đơn (Form Main - Sub)");
        AddParagraph(doc, "• Mô tả: Tiếp nhận yêu cầu mua hàng từ khách, chọn nhân viên lập đơn, thêm nhiều cuốn sách vào lưới chi tiết, áp dụng mã voucher giảm giá, kiểm tra số lượng tồn kho theo thời gian thực và lưu trữ an toàn bằng giao dịch SQL Server (SqlTransaction).");
        AddParagraph(doc, "• Thiết kế giao diện Main-Sub: Màn hình hiển thị danh sách Hóa đơn (Master) ở trên và danh sách Chi tiết các cuốn sách trong đơn (Detail) ở dưới. Khi người dùng click chọn 1 dòng Hóa đơn thì hệ thống lập tức nạp danh sách 'n' dòng sản phẩm tương ứng thông qua quan hệ 1-n.");
        AddParagraph(doc, "• Nút bấm tra cứu nhanh [...]: Tại ô chọn Khách hàng và ô chọn Sách, có bố trí nút bấm ba chấm [...]. Khi click, hệ thống bật mở form tìm kiếm con QuickLookupDialogForm, người dùng tìm và nhấp chọn, kết quả được gán vào biến static (QuickLookupDialogForm.SelectedId) và tự động điền ngược trở lại form chính.");
        AddParagraph(doc, "• Thuyết minh công thức tính toán:\n" +
                          "   - Thành tiền từng dòng chi tiết:  ThanhTien_dong = SoLuong × DonGiaBan\n" +
                          "   - Tổng tiền hàng:                 TongTienHang = ∑ ThanhTien_dong\n" +
                          "   - Tiền chiết khấu voucher:       TienGiam = TongTienHang × (PhanTramGiam / 100)\n" +
                          "   - Tổng tiền thanh toán:          ThanhToan = TongTienHang - TienGiam + PhiVanChuyen\n" +
                          "   - Cập nhật tồn kho tự động:       SoLuongTon_moi = SoLuongTon_cu - SoLuongBan  (khi tạo hóa đơn)\n" +
                          "   - Hoàn trả kho khi hủy đơn:      SoLuongTon_moi = SoLuongTon_cu + SoLuongBan  (khi hủy hóa đơn)");
        AddParagraph(doc, "• Xử lý hàm InsertOrder (Tầng DAO):\n" +
                          "   - Đầu vào: MaHD, ThongTinKhach, DanhSachDongHang (List<OrderItem>), MaVoucher.\n" +
                          "   - Xử lý: Mở Transaction, INSERT bảng HD, lặp duyệt INSERT từng dòng CTHD, chạy lệnh UPDATE Sach trừ cột SoLuongTon, kiểm tra số dư tồn nếu < 0 thì ROLLBACK ngay lập tức, ngược lại COMMIT.\n" +
                          "   - Đầu ra: Kết quả thực thi thành công (bool / void).");

        AddHeading2(doc, "2. Chức năng Nhập kho & Quản lý Nhà cung cấp");
        AddParagraph(doc, "• Mô tả: Tiếp nhận lô sách nhập từ Nhà cung cấp, ghi nhận số lượng và đơn giá nhập, tự động gia tăng số lượng tồn trong kho.");
        AddParagraph(doc, "• Thuyết minh công thức tính toán:\n" +
                          "   - Thành tiền dòng nhập:          ThanhTienNhap = SoLuongNhap × DonGiaNhap\n" +
                          "   - Tổng chi phí nhập lô hàng:     TongChi = ∑ ThanhTienNhap\n" +
                          "   - Cập nhật tăng tồn kho:         SoLuongTon_moi = SoLuongTon_cu + SoLuongNhap");

        AddHeading2(doc, "3. Chức năng Quản lý Sách & Danh mục ấn phẩm");
        AddParagraph(doc, "• Mô tả: Xem danh sách, tìm kiếm nâng cao, Thêm sách mới, Sửa thông tin, Ẩn sách (ngừng kinh doanh) và Xóa sách.");
        AddParagraph(doc, "• Ràng buộc nghiệp vụ (BUS Validation):\n" +
                          "   - Tên sách không được rỗng, độ dài từ 1 - 250 ký tự; Giá bán phải lớn hơn 0.\n" +
                          "   - Kiểm tra ràng buộc giao dịch: Trước khi xóa sách, hàm BookHasTransactions kiểm tra trong bảng CTHD và CTPNH. Nếu sách đã từng bán hoặc từng nhập, hệ thống chặn xóa cứng và yêu cầu chuyển sang trạng thái Ẩn để bảo toàn lịch sử sổ sách kế toán.\n" +
                          "   - Tìm kiếm trên cấu trúc ArrayList: Hàm SearchBooksByArrayList nạp danh mục sách vào ArrayList và duyệt tuần tự theo đúng yêu cầu đề bài.");

        AddHeading2(doc, "4. Chức năng Quản lý Nhân sự & Phân quyền");
        AddParagraph(doc, "• Mô tả: Quản lý hồ sơ nhân viên, tính lương cơ bản, liên kết tài khoản hệ thống (Admin, Manager, Staff, Warehouse) và khóa tài khoản khi nghỉ việc.");
        AddParagraph(doc, "• Bảo mật mật khẩu: Mật khẩu của nhân viên khi nhập thô được băm an toàn thông qua chuẩn SHA-256 kèm Salt tại tầng BUS trước khi gửi xuống DAO; CSDL tuyệt đối không lưu văn bản thô.");
        AddParagraph(doc, "• Công thức tính lương tổng:   TongLuong = LuongCoBan × HeSoLuong + ThuongDoanhSo");

        AddHeading2(doc, "5. Chức năng Tìm kiếm Nâng cao (Advanced Expression Search)");
        AddParagraph(doc, "• Mô tả: Bộ phân tích biểu thức ManagementSearchExpression hỗ trợ người dùng tìm kiếm dữ liệu mềm dẻo bằng các phép toán logic AND, OR, NOT và so sánh số học >, >=, <, <=, != trên một hoặc nhiều trường đồng thời.\n" +
                          "  Ví dụ cú pháp: (giá > 100000 AND tồn kho <= 5) OR tên sách = \"Lập trình C#\"");

        AddHeading2(doc, "6. Chức năng Thống kê Tài chính Đa chiều (Báo cáo 4 Quý)");
        AddParagraph(doc, "Hệ thống xây dựng 3 bảng ma trận thống kê tài chính trực quan, nhóm theo 4 Quý (Q1: Th1-3, Q2: Th4-6, Q3: Th7-9, Q4: Th10-12) và Tổng cộng (TC):\n" +
                          "  a. Báo cáo Tổng thu (Hóa đơn), Tổng chi (Phiếu nhập) và Lợi nhuận (Thu - Chi) theo khoảng thời gian tùy chọn và theo Tháng/Quý/Năm.\n" +
                          "  b. Bảng thống kê Doanh thu Hóa đơn theo Nhân viên và 4 Quý: Ma trận gồm Cột NV, Q1, Q2, Q3, Q4, TC.\n" +
                          "  c. Bảng thống kê Doanh thu Hóa đơn theo Khách hàng và 4 Quý: Ma trận gồm Cột KH, Q1, Q2, Q3, Q4, TC.\n" +
                          "  d. Bảng thống kê Doanh thu Hóa đơn theo Sản phẩm và 4 Quý: Ma trận gồm Cột Tên Sách, Q1, Q2, Q3, Q4, TC.");

        AddHeading2(doc, "7. Chức năng Xuất - Nhập Excel và Xuất Báo cáo PDF");
        AddParagraph(doc, "• Export - Import Excel (.xlsx, .xls, .csv): Tích hợp thư viện NPOI cho phép xuất báo cáo doanh thu, xuất danh sách tồn kho sách ra file Excel và nạp dữ liệu sách từ file Excel vào cơ sở dữ liệu.\n" +
                          "• Xuất PDF trực tiếp: In hóa đơn thanh toán giao cho khách, in phiếu kiểm kho và kết xuất toàn bộ biểu đồ thống kê sang tài liệu PDF thông qua cơ chế PrintDocument / Microsoft Print to PDF.");

        // PHẦN IV
        AddHeading1(doc, "IV. HƯỚNG DẪN CÀI ĐẶT VÀ KIẾN TRÚC 3 LỚP");

        AddHeading2(doc, "1. Cấu trúc phân rã dự án theo mô hình 3 lớp (3-Tier Architecture)");
        AddParagraph(doc, "Hệ thống được tổ chức thành các Project C# phân tách rõ ràng, tuân thủ nguyên tắc Single Responsibility Principle (SRP):\n" +
                          "• Tầng GUI (Presentation Layer) - TrangSach.Management.GUI:\n" +
                          "   - Chứa các Windows Forms giao diện (ManagementForm, OrderEditorForm, QuickLookupDialogForm, ReportDashboardForm, FinanceChartsForm).\n" +
                          "   - Chỉ tiếp nhận sự kiện giao diện và hiển thị dữ liệu; tuyệt đối không chứa câu lệnh SQL.\n" +
                          "• Tầng BUS (Business Logic Layer) - TrangSach.BUS:\n" +
                          "   - Chứa các Service xử lý nghiệp vụ: AdminBookService, AdminOrderService, AdminCustomerService, AdminEmployeeService, AdminMetadataService, AdminReportsService, AdminParameterService.\n" +
                          "   - Quản lý dữ liệu trong bộ nhớ RAM (List<T>, ArrayList), kiểm tra tính hợp lệ (Validation) và xử lý băm mật khẩu.\n" +
                          "• Tầng DAO (Data Access Layer) - TrangSach.DAO:\n" +
                          "   - Chứa các Repository thao tác SQL Server: MyConnection, BookDao, OrderDao, CustomerDao, EmployeeDao, AccountDao, ParameterDao, ReportDao, InventoryDao.\n" +
                          "   - Thực thi các truy vấn SQL thuần (SELECT, INSERT, UPDATE, DELETE, Transaction) và trả kết quả DTO về cho BUS.\n" +
                          "• Tầng Shared (Data Transfer Objects) - TrangSach.Shared.DTO:\n" +
                          "   - Chứa các đối tượng truyền tải dữ liệu giữa 3 tầng độc lập.");

        AddHeading2(doc, "2. Cách thức kết nối Cơ sở dữ liệu");
        AddParagraph(doc, "• Hệ quản trị: Microsoft SQL Server 2019 / 2022.\n" +
                          "• Tên CSDL: TrangSachDb.\n" +
                          "• File script tạo bảng & dữ liệu mẫu: docs/InitDatabase.sql và docs/SampleData.sql.\n" +
                          "• Chuỗi kết nối được cấu hình tập trung trong lớp DbConnection và MyConnection:\n" +
                          "   Server=LAPTOP-L9F9N1TE;Database=TrangSachDb;User Id=sa;Password=123456;TrustServerCertificate=True;Connect Timeout=15;\n" +
                          "• Hệ thống hỗ trợ lưu trữ và hiển thị tiếng Việt có dấu 100% nhờ sử dụng các trường kiểu NVARCHAR và đối tượng SqlCommand Unicode.");

        AddHeading2(doc, "3. Công cụ và Thư viện sử dụng trong đồ án");
        AddParagraph(doc, "• Ngôn ngữ & Nền tảng: C# 13, .NET 10.0 (LTS Modern C#), Windows Forms Desktop.\n" +
                          "• Môi trường phát triển: Microsoft Visual Studio 2022 / JetBrains Rider / VS Code.\n" +
                          "• Microsoft.Data.SqlClient (v5.2.2): Thư viện chính thức truy xuất Microsoft SQL Server tốc độ cao.\n" +
                          "• NPOI (v2.7.2): Thư viện xử lý đọc/ghi file bảng tính Microsoft Excel (.xlsx, .xls) và Word (.docx) độc lập không phụ thuộc Microsoft Office.");

        // PHẦN V
        AddHeading1(doc, "V. SẢN PHẨM ĐỒ ÁN VÀ KẾT LUẬN");
        AddParagraph(doc, "• Mã nguồn hoàn chỉnh của đồ án được quản lý phiên bản trên Git và lưu trữ tại kho lưu trữ:\n" +
                          "   Link Repository: https://github.com/hoangtuan342/Bookstore_Management_with_Windows_Form.git\n" +
                          "• Toàn bộ các tiêu chí đề ra trong Đề cương môn học và Yêu cầu đồ án của GVHD Phùng Thái Thiên Trang đã được hoàn thành 100%, đáp ứng trọn vẹn cả yêu cầu gói 50% kiểm tra giữa kỳ và gói 100% bảo vệ đồ án kết thúc học phần.");

        // Lưu tài liệu Word
        try
        {
            using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            doc.Write(fs);
            Console.WriteLine($"[✓] Đã tạo thành công file Báo cáo đồ án tại: {outputPath}");
        }
        catch (IOException)
        {
            string dir = Path.GetDirectoryName(outputPath)!;
            string name = Path.GetFileNameWithoutExtension(outputPath);
            string ext = Path.GetExtension(outputPath);
            string fallback = Path.Combine(dir, $"{name}_v2{ext}");
            using var fs = new FileStream(fallback, FileMode.Create, FileAccess.Write);
            doc.Write(fs);
            Console.WriteLine($"[!] File gốc bị khóa, đã lưu báo cáo sang: {fallback}");
        }
    }

    private static void AddCoverLine(XWPFDocument doc, string text, double fontSize, bool bold, int spaceBefore, int spaceAfter)
    {
        var p = doc.CreateParagraph();
        p.Alignment = ParagraphAlignment.CENTER;
        p.SpacingBefore = spaceBefore;
        p.SpacingAfter = spaceAfter;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = fontSize;
        r.IsBold = bold;
        r.SetColor("000000");
        r.SetText(text);
    }

    private static void AddInfoRun(XWPFParagraph p, string text, bool bold)
    {
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.IsBold = bold;
        r.SetColor("000000");
        r.SetText(text);
    }

    private static void AddHeading1(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 240;
        p.SpacingAfter = 100;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 14;
        r.IsBold = true;
        r.SetColor("1E3A8A"); // Navy blue
        r.SetText(text);
    }

    private static void AddHeading2(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 160;
        p.SpacingAfter = 60;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.IsBold = true;
        r.SetColor("0F766E"); // Teal
        r.SetText(text);
    }

    private static void AddParagraph(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 40;
        p.SpacingAfter = 80;
        p.IndentationFirstLine = 720; // Thụt đầu dòng 0.5 inch (khoảng 1.27cm) theo chuẩn luận văn
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.SetColor("1F2937");
        r.SetText(text);
    }
}
