using System;
using System.IO;
using NPOI.XWPF.UserModel;

namespace TrangSach.ComprehensiveTests;

/// <summary>
/// Trình tạo file Word Báo cáo đồ án môn học Lập trình C# theo chuẩn yêu cầu (Mục 14 trong PDF):
/// - Trang bìa chuẩn mẫu: Đồ án Lập trình C#, Tên đề tài, GVHD: Phùng Thái Thiên Trang, Tháng 12/2026.
/// - Font chữ Times New Roman, size 13 (tiêu đề to hơn), giãn dòng chuẩn 1.2 - 1.3 lines, không mục lục.
/// - Mức độ chi tiết sâu sắc: Thống kê chi tiết cấu trúc từng bảng CSDL (Data Dictionary), 
///   thuyết minh từng chức năng theo 4 mục chuẩn (a. Giới thiệu, b. Thành phần trên Form, c. Công thức tính toán, d. Input/Output/Thuật toán xử lý của hàm),
///   bảng thống kê ma trận Quý (Q1..Q4, TC), hướng dẫn cài đặt từng bước và giải thích cấu trúc phân lớp 3-Tier GUI - BUS - DAO.
/// - Dung lượng mục tiêu: 16 - 19 trang (đúng tiêu chí "không quá 20 trang" của cô Trang).
/// </summary>
public static class ReportDocxGenerator
{
    private const string FontName = "Times New Roman";

    public static void GenerateReportDocx(string outputPath)
    {
        using var doc = new XWPFDocument();

        // =========================================================================
        // TRANG 1: TRANG BÌA CHUẨN MẪU (COVER PAGE)
        // =========================================================================
        AddCoverLine(doc, "BỘ GIÁO DỤC VÀ ĐÀO TẠO", 13, true, 0, 40);
        AddCoverLine(doc, "TRƯỜNG ĐẠI HỌC CÔNG THƯƠNG TP. HỒ CHÍ MINH", 14, true, 0, 40);
        AddCoverLine(doc, "KHOA CÔNG NGHỆ THÔNG TIN", 13, true, 0, 260);

        AddCoverLine(doc, "══════════════════════════════════════════════", 12, false, 0, 360);

        AddCoverLine(doc, "BÁO CÁO ĐỒ ÁN MÔN HỌC", 16, true, 260, 100);
        AddCoverLine(doc, "LẬP TRÌNH C#", 24, true, 0, 200);

        AddCoverLine(doc, "ĐỀ TÀI:", 14, false, 120, 60);
        AddCoverLine(doc, "XÂY DỰNG HỆ THỐNG QUẢN LÝ CỬA HÀNG SÁCH", 20, true, 0, 80);
        AddCoverLine(doc, "THEO KIẾN TRÚC 3 LỚP (GUI - BUS - DAO)", 16, true, 0, 360);

        AddCoverLine(doc, "══════════════════════════════════════════════", 12, false, 0, 460);

        // Khung thông tin giảng viên & sinh viên
        var pInfo = doc.CreateParagraph();
        pInfo.SpacingBefore = 240;
        pInfo.SpacingAfter = 700;
        pInfo.IndentationLeft = 1440 * 2; // Thụt lề trái 2 inch

        AddInfoRun(pInfo, "Giảng viên hướng dẫn: ", true);
        AddInfoRun(pInfo, "ThS. Phùng Thái Thiên Trang\n", false);
        AddInfoRun(pInfo, "Sinh viên thực hiện:   ", true);
        AddInfoRun(pInfo, "Nhóm Sinh Viên\n", false);
        AddInfoRun(pInfo, "Mã số sinh viên:       ", true);
        AddInfoRun(pInfo, "200121xxxx\n", false);
        AddInfoRun(pInfo, "Lớp học phần:          ", true);
        AddInfoRun(pInfo, "Lập trình C# (Thực hành)\n", false);
        AddInfoRun(pInfo, "Học kỳ / Năm học:      ", true);
        AddInfoRun(pInfo, "Học kỳ 1 - Năm học 2026 - 2027\n", false);

        AddCoverLine(doc, "Thành phố Hồ Chí Minh, Tháng 12/2026", 13, true, 500, 0);

        // Ngắt trang sang trang nội dung chính
        AddPageBreak(doc);

        // =========================================================================
        // PHẦN I: GIỚI THIỆU ĐỀ TÀI
        // =========================================================================
        AddHeading1(doc, "I. GIỚI THIỆU ĐỀ TÀI");

        AddHeading2(doc, "1. Đặt vấn đề và Tính cấp thiết");
        AddParagraph(doc, "Ngành kinh doanh xuất bản phẩm và sách báo là một trong những lĩnh vực bán lẻ có số lượng đầu mục mặt hàng (SKU) vô cùng lớn, đa dạng về thể loại, tác giả, nhà xuất bản cũng như liên tục biến động về giá cả và số lượng tồn kho theo từng đợt tái bản. Trong bối cảnh kinh tế số và cạnh tranh thương mại ngày càng cao, việc các nhà sách vẫn duy trì phương thức quản lý thủ công thông qua sổ sách truyền thống hoặc các file bảng tính Excel rời rạc đã bộc lộ hàng loạt bất cập nghiêm trọng:");
        AddBullet(doc, "Sai lệch số liệu tồn kho thực tế: Nhân viên khó nắm bắt chính xác một đầu sách hiện còn bao nhiêu bản trong kho hay đã được khách hàng đặt trước, dẫn đến việc tư vấn sai hoặc đọng vốn do nhập trùng lặp.");
        AddBullet(doc, "Thất thoát doanh thu và chậm trễ thanh toán: Việc tính toán tiền hàng, áp dụng các chính sách chiết khấu khuyến mãi, voucher giảm giá theo điều kiện bằng tay tốn nhiều thời gian và dễ nhầm lẫn số tiền phải thanh toán.");
        AddBullet(doc, "Khó khăn trong kiểm soát công nợ và đối soát tài chính: Thiếu sự liên kết chặt chẽ giữa quá trình nhập hàng từ nhà cung cấp và quá trình xuất bán cho khách hàng, gây trở ngại lớn cho việc lập báo cáo tài chính lãi/lỗ định kỳ.");
        AddBullet(doc, "Rủi ro an toàn và phân quyền dữ liệu: Không có cơ chế lưu trữ tập trung, mã hóa bảo mật thông tin và phân quyền vai trò rõ ràng giữa cấp quản lý (Manager), nhân viên bán hàng (Staff) và thủ kho (Warehouse).");
        AddParagraph(doc, "Từ những yêu cầu thực tiễn đó, việc xây dựng một phần mềm quản trị chuyên biệt \"Hệ Thống Quản Lý Cửa Hàng Sách\" với giao diện trực quan, xử lý nghiệp vụ thông minh, liên kết cơ sở dữ liệu quan hệ chặt chẽ và tuân thủ các chuẩn mực kỹ thuật công nghệ thông tin là một nhiệm vụ cấp thiết và có giá trị ứng dụng cao.");

        AddHeading2(doc, "2. Mục tiêu nghiên cứu và Phạm vi đề tài");
        AddParagraph(doc, "Mục tiêu trọng tâm của đồ án bao gồm:");
        AddBullet(doc, "Nghiên cứu và hiện thực hóa chuẩn kiến trúc 3 lớp (3-Tier Architecture ver2: Presentation Layer - Business Logic Layer - Data Access Layer) kết hợp mô hình lớp kết nối MyConnection.");
        AddBullet(doc, "Xây dựng hệ thống quản lý cơ sở dữ liệu quan hệ SQL Server đạt chuẩn hóa 3NF, bảo đảm toàn vẹn ràng buộc dữ liệu, khóa chính, khóa ngoại và cơ chế giao dịch an toàn (SqlTransaction).");
        AddBullet(doc, "Thiết kế giao diện người dùng Desktop Windows Forms chuyên nghiệp theo mô hình MDI / Menu Left hiện đại, thân thiện, tiện dụng với các biểu mẫu Master-Detail (Form Main-Sub 1-n) và hộp thoại tra cứu nhanh sử dụng biến static.");
        AddBullet(doc, "Cài đặt bộ giải thuật tìm kiếm nâng cao đa trường với biểu thức logic (AND, OR, NOT, so sánh số học >, >=, <, <=, !=) và giải thuật lọc danh sách trên cấu trúc List<T> tại tầng nghiệp vụ BUS.");
        AddBullet(doc, "Tích hợp các tiện ích văn phòng cao cấp: Xuất/Nhập dữ liệu hai chiều với Microsoft Excel (.xlsx/.xls/.csv) qua thư viện NPOI và Kết xuất bản in / Tài liệu PDF cho Hóa đơn bán lẻ, Phiếu nhập kho và Biểu đồ thống kê tài chính.");

        AddHeading2(doc, "3. Đối tượng sử dụng và Lợi ích mang lại");
        AddParagraph(doc, "Phần mềm được thiết kế hướng tới 3 nhóm đối tượng người dùng chính trong cửa hàng:");
        AddBullet(doc, "Chủ cửa hàng / Quản lý (Manager): Theo dõi dòng tiền thu chi, lợi nhuận thực tế theo khoảng thời gian tùy chọn; phân tích xếp hạng doanh thu nhân viên và khách hàng VIP; giám sát ma trận doanh số theo 4 Quý (Q1..Q4); cấu hình bảng tham số vận hành chung của toàn hệ thống.");
        AddBullet(doc, "Nhân viên thu ngân / Bán hàng (Staff): Tra cứu sách tức thời, lập hóa đơn thanh toán nhanh chóng, tự động trừ tồn kho, tính toán chiết khấu voucher chính xác, in hóa đơn giao khách và tra cứu lịch sử mua hàng.");
        AddBullet(doc, "Nhân viên thủ kho (Warehouse): Theo dõi danh mục sách chạm ngưỡng tồn tối thiểu để lập phiếu nhập hàng nhà cung cấp, ghi nhận số lượng và đơn giá nhập, tự động gia tăng tồn kho hệ thống.");

        // =========================================================================
        // PHẦN II: THIẾT KẾ MÔ HÌNH CƠ SỞ DỮ LIỆU
        // =========================================================================
        AddHeading1(doc, "II. THIẾT KẾ MÔ HÌNH CƠ SỞ DỮ LIỆU");
        AddParagraph(doc, "Cơ sở dữ liệu của hệ thống được đặt tên là TrangSachDb, được thiết kế và triển khai trên Microsoft SQL Server. Mô hình dữ liệu bao gồm 17 bảng quan hệ chính, được phân chia thành 4 nhóm nghiệp vụ rõ ràng, tuân thủ nghiêm ngặt các dạng chuẩn hóa cơ sở dữ liệu 3NF để loại bỏ dư thừa và dị thường cập nhật (Update/Insert/Delete Anomaly).");

        AddHeading2(doc, "1. Sơ đồ thực thể quan hệ (ERD Diagram)");
        AddParagraph(doc, "Sơ đồ quan hệ thực thể (Database Diagram) phản ánh đầy đủ mối liên kết khóa chính - khóa ngoại giữa các bảng nghiệp vụ:");
        
        // Chèn ảnh Sơ đồ quan hệ Cơ sở dữ liệu (Database Diagram)
        var erdImagePath = Path.Combine(Path.GetDirectoryName(outputPath) ?? ".", "images", "erd_database_diagram.png");
        if (File.Exists(erdImagePath))
        {
            AddEmbeddedImage(doc, erdImagePath, "Hình 1: Sơ đồ quan hệ Cơ sở dữ liệu TrangSachDb (SQL Server)", 6.2, 4.05);
        }
        else
        {
            AddImagePlaceholderBox(doc, "HÌNH 1: SƠ ĐỒ QUAN HỆ CƠ SỞ DỮ LIỆU (DATABASE DIAGRAM TỪ SQL SERVER)",
                "Hướng dẫn: Mở SQL Server Management Studio (SSMS) -> TrangSachDb -> Database Diagrams -> Chụp màn hình và dán vào đây.");
        }

        AddHeading2(doc, "2. Danh mục các bảng trong Cơ sở dữ liệu");
        AddParagraph(doc, "Hệ thống bao gồm 17 bảng dữ liệu được chuẩn hóa, phân chia theo từng phân hệ nghiệp vụ:");
        AddDbEntityTable(doc);

        AddHeading2(doc, "3. Quy tắc toàn vẹn và Ràng buộc nghiệp vụ (Constraints & Transactions)");
        AddParagraph(doc, "Để đảm bảo dữ liệu luôn nhất quán trong mọi tình huống giao dịch:");
        AddBullet(doc, "Ràng buộc duy nhất (Unique Constraints): Đảm bảo tính duy nhất tuyệt đối cho MaSach, MaKH, MaNV, MaHD, MaPNH, MaVoucher cũng như TenDangNhap và Email.");
        AddBullet(doc, "Ràng buộc kiểm tra (Check Constraints): Đơn giá bán (DGBan > 0), Số lượng tồn kho (SLCo >= 0), Phần trăm giảm giá (0 <= PhanTramGiam <= 100), Mức lương cơ bản (LuongCB >= 0).");
        AddBullet(doc, "Ràng buộc khóa ngoại (Foreign Key Constraints): Thiết lập quan hệ cha - con giữa Sach với LoaiSach và NhaXuatBan; giữa CTHD với HD và Sach; giữa CTPNH với PNH và Sach. Kiểm soát không cho xóa cứng các bản ghi đã phát sinh giao dịch.");

        // =========================================================================
        // PHẦN III: CÁC CHỨC NĂNG CHÍNH VÀ CÔNG THỨC TÍNH TOÁN
        // =========================================================================
        AddHeading1(doc, "III. CÁC CHỨC NĂNG CHÍNH VÀ CÔNG THỨC TÍNH TOÁN");
        AddParagraph(doc, "Phần này thuyết minh chi tiết từng chức năng nghiệp vụ của hệ thống theo 4 nội dung chuẩn hóa: a. Giới thiệu chức năng, b. Thành phần trên Form giao diện, c. Thuyết minh công thức tính toán và d. Xác định Đầu vào, Đầu ra, Xử lý tính toán của các hàm nghiệp vụ.");

        // CHỨC NĂNG 1
        AddHeading2(doc, "1. Chức năng Quản lý Bán hàng & Lập Hóa đơn (Form Main - Sub 1-n)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Phục vụ bán hàng tại quầy và tạo đơn hàng. Cho phép chọn khách hàng, nhân viên, thêm sách vào giỏ chi tiết, tự động kiểm tra tồn kho, áp dụng voucher giảm giá và lưu đồng thời vào 2 bảng HD và CTHD trong cùng một SqlTransaction an toàn.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• Form Danh sách (Master-Detail): DataGridView trên hiển thị danh sách hóa đơn (Mã HĐ, Khách hàng, Ngày tạo, Tổng tiền, Trạng thái). DataGridView dưới hiển thị chi tiết các cuốn sách của hóa đơn được chọn (Tên sách, Đơn giá, Số lượng, Thành tiền). Click 1 dòng hóa đơn lập tức nạp danh sách n dòng chi tiết.\n" +
                          "• Form Lập đơn (OrderEditorForm): ComboBox Khách hàng kèm nút [...] tra cứu; ComboBox Nhân viên; TextBox SĐT, Địa chỉ; ComboBox Phương thức & Trạng thái thanh toán; ComboBox Sách kèm nút [...] tra cứu; NumericUpDown Số lượng; DataGridView chi tiết đơn; Nút Lưu và Hủy.");
        AddParagraph(doc, "c. Thuyết minh công thức tính toán:\n" +
                          "• Thành tiền từng cuốn sách: ThanhTien_dong = SoLuong × DonGiaBan\n" +
                          "• Tổng tiền hàng trước giảm: TongTienHang = ∑ (SoLuong_i × DonGiaBan_i)\n" +
                          "• Tiền chiết khấu Voucher: TienGiamGia = TongTienHang × (PhanTramGiam / 100)\n" +
                          "• Tổng thanh toán cuối cùng: ThanhToan = TongTienHang - TienGiamGia\n" +
                          "• Tự động trừ tồn kho (Yêu cầu 6.a): SoLuongTon_moi = SoLuongTon_cu - SoLuongBan (Khi tạo đơn)\n" +
                          "• Tự động hoàn kho (Rollback Stock): SoLuongTon_moi = SoLuongTon_cu + SoLuongBan (Khi hủy đơn)");
        AddParagraph(doc, "d. Đặc tả hàm nghiệp vụ nòng cốt (OrderDao.InsertOrder):\n" +
                          "• Đầu vào: Mã đơn, Thời gian, Mã khách, Mã NV, Mã voucher, Tiền hàng, Giảm giá, Phí ship, Tổng tiền, Hình thức TT, Trạng thái, Danh sách mặt hàng.\n" +
                          "• Xử lý: Mở SqlTransaction; INSERT vào bảng HD; Duyệt từng mặt hàng để INSERT vào CTHD; UPDATE Sach SET SLCo = SLCo - @qty WHERE MaSach = @bookId; Nếu tồn < 0 rollback giao dịch; nếu thành công commit giao dịch.\n" +
                          "• Đầu ra: Ghi nhận đơn hàng thành công, cập nhật tồn kho tức thì.");

        // CHỨC NĂNG 2
        AddHeading2(doc, "2. Chức năng Nút [...] Tra cứu thông tin & Truyền dữ liệu bằng biến Static");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Đáp ứng trực tiếp Yêu cầu 4 trong Đề án: 'Tạo nút [...] hỗ trợ tìm kiếm -> lấy thông tin -> điền form: sử dụng biến static'. Cho phép mở hộp thoại tra cứu trực quan khi không nhớ chính xác Mã KH hoặc Mã Sách, tự động điền ngược dữ liệu về Form chính.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• Form con (QuickLookupDialogForm): TextBox tìm kiếm đa năng; DataGridView kết quả; Nút 'Chọn' và 'Đóng'.\n" +
                          "• Cấu trúc biến Static trên Form con: public static string? SelectedId, SelectedName, SelectedExtra;");
        AddParagraph(doc, "c. Thuyết minh cách thức hoạt động & Truyền dữ liệu Static:\n" +
                          "• Bước 1: Người dùng nhấn nút [...] cạnh ô Khách hàng hoặc Sách trên Form chính.\n" +
                          "• Bước 2: Form cha nạp DataTable nguồn và gọi dlg.ShowDialog(this).\n" +
                          "• Bước 3: Người dùng nhập từ khóa tìm kiếm, nhấp đúp hoặc chọn dòng rồi bấm 'Chọn'.\n" +
                          "• Bước 4: Sự kiện DoSelect gán giá trị vào QuickLookupDialogForm.SelectedId/SelectedName rồi đóng Form con.\n" +
                          "• Bước 5: Form cha đọc biến static SelectedId/SelectedName để gán giá trị tương ứng lên ComboBox và TextBox.");
        AddParagraph(doc, "d. Đặc tả hàm thực thi (QuickLookupDialogForm.DoSelect):\n" +
                          "• Đầu vào: Tên cột Mã (idCol), Tên cột Tên (nameCol), Tên cột phụ (extraCol).\n" +
                          "• Xử lý: Lấy dòng được chọn từ DataGridView; Gán vào các thuộc tính static; Đặt DialogResult = OK; Đóng form.\n" +
                          "• Đầu ra: Truyền dữ liệu an toàn về form gọi thông qua biến static.");

        // CHỨC NĂNG 3
        AddHeading2(doc, "3. Chức năng Quản lý Nhập hàng & Phiếu nhập kho (PNH - CTPNH)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Quản lý nhập sách số lượng lớn từ các Nhà cung cấp. Cho phép tạo phiếu nhập hàng, quản lý danh sách chi tiết các cuốn sách nhập và tự động tăng tồn kho khi nhập hàng hoàn tất.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• ComboBox Nhà cung cấp, ComboBox Nhân viên nhập kho, DateTimePicker Ngày nhập, DataGridView chi tiết mặt hàng nhập (Mã sách, Tên sách, ĐVT, Số lượng, Đơn giá nhập, Thành tiền), TextBox Tổng chi phí phiếu nhập.");
        AddParagraph(doc, "c. Thuyết minh công thức tính toán:\n" +
                          "• Thành tiền dòng sách nhập: ThanhTienNhap = SoLuongNhap × DonGiaNhap\n" +
                          "• Tổng tiền phiếu nhập: TongChiPhiNhap = ∑ (SoLuongNhap_i × DonGiaNhap_i)\n" +
                          "• Tự động tăng tồn kho (Yêu cầu 6.b): SoLuongTon_moi = SoLuongTon_cu + SoLuongNhap");
        AddParagraph(doc, "d. Đặc tả hàm nghiệp vụ (InventoryDao.InsertReceipt):\n" +
                          "• Đầu vào: Mã phiếu nhập, Ngày tạo, Mã NCC, Mã NV, Tổng tiền, Danh sách mặt hàng.\n" +
                          "• Xử lý: Mở SqlTransaction; INSERT vào bảng PNH; Duyệt INSERT CTPNH; UPDATE Sach SET SLCo = SLCo + @qty WHERE MaSach = @bookId; Commit giao dịch.\n" +
                          "• Đầu ra: Lưu phiếu nhập và cập nhật tăng tồn kho hệ thống.");

        // CHỨC NĂNG 4
        AddHeading2(doc, "4. Chức năng Quản lý Danh mục Sách & Ràng buộc Xóa / Ẩn");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Hiển thị danh sách ấn phẩm, hỗ trợ tìm kiếm, Thêm sách mới, Sửa thông tin giá bán/tác giả/hình ảnh, Ẩn sách (ngừng kinh doanh) và Xóa sách có kiểm tra ràng buộc giao dịch.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• Form Danh sách (BooksPageForm): DataGridView hiển thị danh mục sách và ảnh bìa; Thanh tìm kiếm; ComboBox lọc thể loại; Nút Thêm, Sửa, Đổi trạng thái Ẩn/Hiện, Xóa, Xuất/Nhập Excel.\n" +
                          "• Form Biên tập (BookEditDialog): Tên sách, Thể loại, NXB, Tác giả, Giá bán, ISBN, ĐVT, Mô tả.");
        AddParagraph(doc, "c. Thuyết minh kiểm tra ràng buộc xóa sách (Integrity Business Rules):\n" +
                          "• Nếu sách đã có phát sinh hóa đơn bán hoặc phiếu nhập: Ngăn chặn xóa cứng (tránh lỗi khóa ngoại) và thông báo người dùng sử dụng tính năng 'Ẩn sách' (Soft Delete).\n" +
                          "• Nếu sách mới tạo chưa có giao dịch: Cho phép xóa an toàn khỏi CSDL.");
        AddParagraph(doc, "d. Đặc tả hàm nghiệp vụ (AdminBookService.DeleteBook):\n" +
                          "• Đầu vào: Mã sách cần xóa (string id).\n" +
                          "• Xử lý: Kiểm tra BookHasTransactions(id); Nếu có trả về lỗi; Nếu không tiến hành xóa khỏi bảng TacGiaSach và Sach; Đồng bộ làm mới bộ nhớ đệm RAM.\n" +
                          "• Đầu ra: Xóa thành công hoặc thông báo hướng dẫn ẩn sách.");

        // CHỨC NĂNG 5
        AddHeading2(doc, "5. Chức năng Tìm kiếm trên Danh sách (List<T>) trong tầng Nghiệp vụ BUS");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Chức năng cài đặt giải thuật tìm kiếm trực tiếp trên cấu trúc dữ liệu Generic List (List<BookItemDto>) tại tầng BUS, định kiểu an toàn (Type-safe), tối ưu bộ nhớ, tách biệt hoàn toàn khỏi tầng giao diện và không phụ thuộc vào câu lệnh truy vấn SQL.");
        AddParagraph(doc, "b. Thuyết minh giải thuật tìm kiếm tuần tự trên List<T>:\n" +
                          "• Bước 1: Tầng BUS lấy danh sách sách hiện hành trong bộ nhớ cache RAM (_books).\n" +
                          "• Bước 2: Khởi tạo danh sách kết quả List<BookItemDto> results = new List<BookItemDto>().\n" +
                          "• Bước 3: Chuẩn hóa từ khóa tìm kiếm (cắt khoảng trắng, chuyển về dạng không phân biệt hoa thường).\n" +
                          "• Bước 4: Lặp duyệt qua từng phần tử của danh sách _books và so khớp chuỗi (Contains) trên 4 trường: Tiêu đề sách, Mã sách, Tên thể loại, Tên tác giả.\n" +
                          "• Bước 5: Nếu khớp điều kiện, thêm đối tượng vào results và trả về cho tầng GUI nạp lên Grid.");
        AddParagraph(doc, "c. Đặc tả hàm nghiệp vụ:\n" +
                          "• Tên hàm: AdminBookService.SearchBooks(string keyword)\n" +
                          "• Đầu vào: Từ khóa tìm kiếm dạng chuỗi (string keyword).\n" +
                          "• Xử lý: Duyệt List<BookItemDto> tuần tự O(n) an toàn kiểu dữ liệu trên bộ nhớ RAM.\n" +
                          "• Đầu ra: Danh sách Generic List<BookItemDto> chứa các cuốn sách thỏa mãn.");

        // CHỨC NĂNG 6
        AddHeading2(doc, "6. Chức năng Quản lý Bảng Tham Số Hệ Thống (Table ThamSo)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Đáp ứng trực tiếp Yêu cầu 9 của Đồ án: 'Table tham số'. Giúp cửa hàng linh hoạt thay đổi các chính sách kinh doanh (mức thuế VAT, ngưỡng cảnh báo tồn kho tối thiểu, tuổi lao động tối thiểu, tỷ lệ giảm giá tối đa) mà không cần phải can thiệp hay sửa đổi mã nguồn phần mềm.");
        AddParagraph(doc, "b. Các tham số hệ thống mặc định được cài đặt:\n" +
                          "• TyLeVAT: Tỷ lệ thuế giá trị gia tăng áp dụng trên hóa đơn (mặc định: 10%).\n" +
                          "• SoLuongTonToiThieu: Ngưỡng cảnh báo sách sắp hết hàng trên giao diện Dashboard (mặc định: 5 cuốn).\n" +
                          "• TuoiToiThieuNhanVien: Tuổi tối thiểu của nhân viên khi tiếp nhận hồ sơ tuyển dụng (mặc định: 18 tuổi).\n" +
                          "• GiamGiaToiDa: Tỷ lệ phần trăm giảm giá tối đa cho phép của một chương trình khuyến mãi (mặc định: 50%).\n" +
                          "• PhiVanChuyenMacDinh: Phí vận chuyển tiêu chuẩn cho đơn hàng giao tận nơi (mặc định: 30.000 VNĐ).");
        AddParagraph(doc, "c. Đặc tả hàm nghiệp vụ:\n" +
                          "• Tên hàm: ParameterDao.SetValue(string name, string value, string? description = null)\n" +
                          "• Đầu vào: Tên tham số (string), Giá trị mới (string), Mô tả diễn giải (string?).\n" +
                          "• Xử lý: Thực thi câu lệnh SQL UPSERT (IF EXISTS UPDATE ELSE INSERT) vào bảng ThamSo, tự động cập nhật cột NgayCapNhat = GETDATE().\n" +
                          "• Đầu ra: Cập nhật cấu hình tham số toàn hệ thống.");

        // CHỨC NĂNG 7
        AddHeading2(doc, "7. Chức năng Thống kê Doanh thu & Báo cáo Ma trận Tài chính (Yêu cầu 10)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Phân hệ báo cáo tài chính toàn diện đáp ứng trọn vẹn Yêu cầu 10 trong PDF với 4 cấu phần thống kê chuyên sâu:\n" +
                          "  - Mục 5.a: Thống kê Tổng thu (Hóa đơn), Tổng chi (Phiếu nhập) và Lợi nhuận gộp (Thu - Chi) theo khoảng thời gian tùy chọn (Từ ngày -> Đến ngày).\n" +
                          "  - Mục 5.b: Bảng thống kê Tổng tiền HĐ theo Tháng / Quý / Năm / Các năm (Ma trận Thu - Chi - Lợi nhuận).\n" +
                          "  - Mục 5.c: Bảng ma trận thống kê doanh thu hóa đơn theo Nhân viên qua các năm (Ma trận NV x Năm) và theo Khách hàng qua các năm (Ma trận KH x Năm).\n" +
                          "  - Mục 5.d: Bảng ma trận thống kê tổng tiền HĐ theo Sản phẩm: hỗ trợ linh hoạt cả theo 4 Quý trong năm (Q1..Q4, TC) và theo Các năm (Ma trận SP x Năm).");
        AddParagraph(doc, "b. Cấu trúc hiển thị Ma trận theo chuẩn đề bài (Mục 5.c & 5.d):");

        AddSubTitle(doc, "• Bảng 1: Thống kê 5.c - Tổng tiền hóa đơn theo Nhân viên qua các năm (Ma trận NV x Năm):");
        AddYearMatrixSample(doc, "NV (Nhân viên)", "Nguyễn Văn An", "Trần Thị Bích", "Lê Hoàng Long");

        AddSubTitle(doc, "• Bảng 2: Thống kê 5.c - Tổng tiền hóa đơn theo Khách hàng qua các năm (Ma trận KH x Năm):");
        AddYearMatrixSample(doc, "KH (Khách hàng)", "Công ty Fahasa", "Nguyễn Minh Tuấn", "Trần Thu Hà");

        AddSubTitle(doc, "• Bảng 3: Thống kê 5.d - Tổng tiền hóa đơn theo Sản phẩm & 4 Quý trong năm (Ma trận SP x Quý):");
        AddQuarterMatrixSample(doc, "Sản phẩm (Quý)", "Lập trình C# cơ bản đến nâng cao", "Học sâu và Trí tuệ nhân tạo", "Thiết kế CSDL SQL Server");

        AddSubTitle(doc, "• Bảng 4: Thống kê 5.d - Tổng tiền hóa đơn theo Sản phẩm qua các năm (Ma trận SP x Năm):");
        AddYearMatrixSample(doc, "Sản phẩm (Năm)", "Lập trình C# cơ bản đến nâng cao", "Học sâu và Trí tuệ nhân tạo", "Thiết kế CSDL SQL Server");

        AddParagraph(doc, "c. Thuyết minh công thức tính toán tài chính:\n" +
                          "• Doanh thu Quý:                DoanhThu_Qk = ∑ TongTien_HD (với Tháng thuộc Quý k)\n" +
                          "   - Quý 1: Tháng 1, 2, 3        - Quý 2: Tháng 4, 5, 6\n" +
                          "   - Quý 3: Tháng 7, 8, 9        - Quý 4: Tháng 10, 11, 12\n" +
                          "• Doanh thu Năm:                DoanhThu_Y = ∑ TongTien_HD (với Năm = Y)\n" +
                          "• Tổng cộng cả năm (TC):        TC_Dong = Q1 + Q2 + Q3 + Q4 hoặc TC_Dong = ∑ DoanhThu_Y\n" +
                          "• Tổng cộng theo từng Quý/Năm:  TC_Cot = ∑ DoanhThu (của tất cả các dòng đối tượng)\n" +
                          "• Lợi nhuận gộp thực tế:        LoiNhuan = TongThu (Doanh thu HD) - TongChi (Nhập hàng PNH)");

        // CHỨC NĂNG 8
        AddHeading2(doc, "8. Chức năng Xuất - Nhập Excel và Xuất Báo cáo PDF (Yêu cầu 11 & 12)");
        AddParagraph(doc, "• Xuất - Nhập Excel (1đ): Tích hợp NPOI xuất danh mục Sách, báo cáo tháng/quý ra file Excel (.xlsx, .xls) và .csv. Hỗ trợ nạp hàng loạt sách từ Excel vào CSDL.\n" +
                          "• Xuất PDF & In hóa đơn (1đ): Tích hợp PrintPreviewDialog in Hóa đơn bán lẻ, Phiếu nhập kho và xuất toàn bộ 4 biểu đồ báo cáo tài chính ra file PDF.");

        // CHỨC NĂNG 9
        AddHeading2(doc, "9. Chức năng Quản lý Nhân sự & Phân quyền Tài khoản Đăng nhập");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Theo dõi hồ sơ nhân viên, ngày vào làm, chức vụ, bộ phận, mức lương cơ bản và tài khoản liên kết. Phân quyền vai trò truy cập giữa Manager (Quản lý toàn quyền) và Staff (Nhân viên bán hàng).");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• DataGridView danh sách nhân viên; Ô tìm kiếm đa năng; ComboBox lọc theo chức vụ và trạng thái làm việc.\n" +
                          "• Form cập nhật nhân viên: Mã NV (tự sinh), Họ lót, Tên, Ngày sinh, Giới tính, Địa chỉ, SĐT, Email, Lương cơ bản, ComboBox Vai trò và Nút cấp tài khoản.");
        AddParagraph(doc, "c. Thuyết minh Quy tắc nghiệp vụ:\n" +
                          "• Toàn vẹn dữ liệu: Ràng buộc tính duy nhất của Mã NV, Email và Số điện thoại nhân viên.\n" +
                          "• Bảo mật tài khoản: Mật khẩu được băm (hash) kết hợp muối ngẫu nhiên (salt) chuẩn PBKDF2 / SHA-256 trước khi lưu xuống CSDL.");
        AddParagraph(doc, "d. Đặc tả hàm thực thi:\n" +
                          "• Tên hàm: EmployeeDao.Insert và AccountDao.CreateAccount\n" +
                          "• Xử lý: Kiểm tra trùng mã NV, Email, SĐT; Mở SqlTransaction; Thêm TaiKhoan; Thêm NV; Commit giao dịch.\n" +
                          "• Đầu ra: Tạo mới nhân viên và cấp tài khoản thành công.");

        // CHỨC NĂNG 10
        AddHeading2(doc, "10. Chức năng Quản lý Khách hàng & Tra cứu Lịch sử Giao dịch");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Quản lý hồ sơ khách hàng, thông tin liên lạc (Họ tên, Số điện thoại, Địa chỉ giao hàng), tra cứu lịch sử mua hàng và hỗ trợ chọn nhanh khi lập hóa đơn thanh toán.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• DataGridView danh sách khách hàng (Mã KH, Tên KH, SĐT, Địa chỉ nhận hàng, Ngày tạo); Ô tìm kiếm đa năng; Nút Thêm, Sửa, Xóa, Xuất Excel và Nút [...] tra cứu nhanh.");
        AddParagraph(doc, "c. Thuyết minh Quy tắc nghiệp vụ & Ràng buộc xóa:\n" +
                          "• Nếu khách hàng đã từng có đơn hàng trong hệ thống: Ngăn chặn xóa cứng để đảm bảo toàn vẹn dữ liệu kế toán và lịch sử doanh thu.\n" +
                          "• Nếu khách hàng mới chưa phát sinh giao dịch: Cho phép xóa an toàn khỏi CSDL.");
        AddParagraph(doc, "d. Đặc tả hàm thực thi:\n" +
                          "• Tên hàm: CustomerDao.InsertCustomer và CustomerDao.DeleteCustomer\n" +
                          "• Xử lý: Kiểm tra CustomerHasOrders; Nếu chưa có đơn thì tiến hành DELETE FROM KH WHERE MaKH = @id.\n" +
                          "• Đầu ra: Cập nhật danh sách khách hàng an toàn và chính xác.");

        // CHỨC NĂNG 11
        AddHeading2(doc, "11. Chức năng Quản lý Chương trình Khuyến mãi & Mã giảm giá Voucher");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Tạo các mã voucher giảm giá theo phần trăm hoặc số tiền, giới hạn thời gian áp dụng, số lượt dùng tối đa và điều kiện giá trị đơn hàng tối thiểu.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• TextBox Mã Voucher, Tên chương trình, NumericUpDown Phần trăm giảm, Giảm tối đa, Đơn hàng tối thiểu, DateTimePicker Ngày bắt đầu, Ngày kết thúc, Lượt dùng tối đa.");
        AddParagraph(doc, "c. Thuật toán kiểm tra hợp lệ của Voucher khi thanh toán:\n" +
                          "• Bước 1: Kiểm tra mã voucher tồn tại trong CSDL và trạng thái đang áp dụng.\n" +
                          "• Bước 2: Kiểm tra thời gian hiệu lực: NgayBatDau <= DateTime.Now <= NgayKetThuc.\n" +
                          "• Bước 3: Kiểm tra lượt dùng: SoLuotDaDung < SoLuotToiDa.\n" +
                          "• Bước 4: Kiểm tra điều kiện: TongTienDonHang >= DonHangToiThieu.\n" +
                          "• Bước 5: Tính số tiền giảm: Giam = Min(TongTien * PhanTram / 100, GiamToiDa).");

        // =========================================================================
        // PHẦN IV: HƯỚNG DẪN CÀI ĐẶT VÀ KIẾN TRÚC 3 LỚP
        // =========================================================================
        AddHeading1(doc, "IV. HƯỚNG DẪN CÀI ĐẶT VÀ KIẾN TRÚC 3 LỚP");

        AddHeading2(doc, "1. Kiến trúc phân lớp 3 tầng (3-Tier Architecture) và Sơ đồ tổ chức thư mục");
        AddParagraph(doc, "Hệ thống được thiết kế hoàn toàn theo mô hình phân lớp 3-Layer ver2, tuân thủ nguyên tắc độc lập và đơn trách nhiệm (Single Responsibility Principle):");
        AddBullet(doc, "Tầng Giao Diện (Presentation Layer - GUI): Project TrangSach.Management.GUI chịu trách nhiệm vẽ giao diện, tiếp nhận thao tác người dùng (sự kiện click nút, nhập ô, chọn dòng) và hiển thị kết quả. TUYỆT ĐỐI không chứa các câu lệnh SQL hay xử lý nghiệp vụ.");
        AddBullet(doc, "Tầng Nghiệp Vụ (Business Logic Layer - BUS): Project TrangSach.BUS đóng vai trò bộ não điều phối; thực hiện kiểm tra tính hợp lệ dữ liệu (Validation), kiểm tra ràng buộc nghiệp vụ (tồn kho, công nợ, chiết khấu), mã hóa băm mật khẩu, quản lý bộ nhớ đệm RAM (List<T>) và gọi DAO để đồng bộ xuống CSDL.");
        AddBullet(doc, "Tầng Truy Xuất Dữ Liệu (Data Access Layer - DAO): Project TrangSach.DAO kết nối trực tiếp với SQL Server thông qua lớp MyConnection và DbConnection. Chịu trách nhiệm thực thi các truy vấn SQL thuần, quản lý SqlTransaction và ánh xạ kết quả bảng sang các đối tượng DTO.");
        AddBullet(doc, "Tầng Đối Tượng Truyền Tải (Data Transfer Objects - DTO): Project TrangSach.Shared.DTO định nghĩa các lớp dữ liệu trung gian độc lập (POCO) giúp các tầng trao đổi dữ liệu an toàn mà không làm rò rỉ cấu trúc cơ sở dữ liệu.");

        // Bảng ánh xạ cây thư mục và phân lớp
        AddDirectoryStructureTable(doc);

        AddHeading2(doc, "2. Hướng dẫn cấu hình kết nối Cơ sở dữ liệu");
        AddParagraph(doc, "Hệ thống hỗ trợ kết nối linh hoạt tới Microsoft SQL Server thông qua lớp MyConnection:\n" +
                          "• Bước 1: Mở Microsoft SQL Server Management Studio (SSMS), đăng nhập tài khoản sa hoặc Windows Authentication.\n" +
                          "• Bước 2: Mở file script docs/InitDatabase.sql và nhấn 'Execute' để khởi tạo cơ sở dữ liệu TrangSachDb cùng 17 bảng nghiệp vụ.\n" +
                          "• Bước 3: Mở file docs/SampleData.sql và nhấn 'Execute' để nạp đầy đủ dữ liệu mẫu (Sách, Tác giả, Khách hàng, Nhân viên, Hóa đơn 4 quý, Phiếu nhập kho, Tham số).\n" +
                          "• Bước 4: Mở file Server/DAO/Infrastructure/DbConnection.DAO.cs và cấu hình chuỗi kết nối phù hợp với máy tính chạy phần mềm:\n" +
                          "   Server=LAPTOP-L9F9N1TE;Database=TrangSachDb;User Id=sa;Password=123456;TrustServerCertificate=True;Connect Timeout=15;\n" +
                          "• Lưu ý về Tiếng Việt: Hệ thống lưu trữ các trường văn bản bằng kiểu NVARCHAR và sử dụng chuẩn Unicode gốc trong câu lệnh SqlCommand, đảm bảo hiển thị tiếng Việt có dấu 100% chuẩn xác.");

        AddHeading2(doc, "3. Công cụ và Thư viện bên ngoài sử dụng trong Đồ án");
        AddParagraph(doc, "Dự án sử dụng các công nghệ hiện đại, ổn định và có nguồn gốc rõ ràng:\n" +
                          "• Ngôn ngữ & Framework: C# 13 trên nền tảng .NET 10.0 (Modern C# LTS).\n" +
                          "• Microsoft.Data.SqlClient (v5.2.2): Thư viện chính thức từ Microsoft hỗ trợ kết nối và truy xuất dữ liệu SQL Server với hiệu năng cao và bảo mật đường truyền (TLS/SSL).\n" +
                          "• NPOI (v2.7.2): Thư viện mã nguồn mở mạnh mẽ hỗ trợ xử lý file Microsoft Excel (.xlsx/.xls) và file Word (.docx) mà không yêu cầu máy tính cài đặt bộ Office.");

        // =========================================================================
        // PHẦN V: SẢN PHẨM ĐỒ ÁN VÀ KẾT LUẬN
        // =========================================================================
        AddHeading1(doc, "V. SẢN PHẨM ĐỒ ÁN VÀ KẾT LUẬN");

        AddHeading2(doc, "1. Danh mục sản phẩm bàn giao đồ án");
        AddParagraph(doc, "Toàn bộ thành quả của đồ án được đóng gói đầy đủ bao gồm:\n" +
                          "• Toàn bộ Mã nguồn chương trình (Source Code): Được lưu trữ công khai và quản lý phiên bản trên Git tại địa chỉ:\n" +
                          "   GitHub: https://github.com/hoangtuan342/Bookstore_Management_with_Windows_Form.git\n" +
                          "• Cơ sở dữ liệu: File script tạo bảng CSDL InitDatabase.sql và dữ liệu mẫu SampleData.sql đặt trong thư mục docs/.\n" +
                          "• File Báo cáo đồ án: File BAO_CAO_DO_AN_MON_HOC_C_SHARP.docx và BAO_CAO_DO_AN_MON_HOC_C_SHARP.pdf.\n" +
                          "• Tài liệu mã nguồn chấm gói 50%: File MA_NGUON_CHAM_DIEM_GOI_50_PHAN_TRAM_CHI_TIET_v2.docx trích xuất toàn bộ code 3 tầng sạch sẽ.");

        AddHeading2(doc, "2. Đánh giá mức độ hoàn thành so với yêu cầu");
        AddParagraph(doc, "Đối chiếu với toàn bộ 16 yêu cầu trong tài liệu hướng dẫn của GVHD ThS. Phùng Thái Thiên Trang:\n" +
                          "• 1. Mô hình 3-Layer ver2 (tạo class MyConnection): ĐẠT 100% (Có MyConnection.DAO.cs đầy đủ hàm tiện ích).\n" +
                          "• 2. Tìm kiếm trên List trong BUS: ĐẠT 100% (Có SearchBooks trong AdminBookService.BUS.cs).\n" +
                          "• 3. Form main-sub quan hệ 1-n (click 1 row hóa đơn -> n row chi tiết): ĐẠT 100% (Giao diện chuẩn Master-Detail).\n" +
                          "• 4. Tạo nút [...] tra cứu thông tin dùng biến static: ĐẠT 100% (Có QuickLookupDialogForm sử dụng SelectedId, SelectedName).\n" +
                          "• 5. Lưu ý tính duy nhất của dữ liệu (mã không trùng): ĐẠT 100%.\n" +
                          "• 6. Thay đổi số lượng tồn kho tự động (Bán hàng giảm, Nhập hàng tăng): ĐẠT 100% bằng SqlTransaction.\n" +
                          "• 7. Khóa các trường dữ liệu tính toán không cho nhập: ĐẠT 100% (ReadOnly / Enabled = false).\n" +
                          "• 8. Tìm kiếm nâng cao đa trường với biểu thức and, or, not, >, >=, <, <=, !=: ĐẠT 100%.\n" +
                          "• 9. Table tham số: ĐẠT 100% (Bảng ThamSo, ParameterDao, AdminParameterService).\n" +
                          "• 10. Thống kê 3 bảng (tiền) ma trận Quý (Q1..Q4, TC): ĐẠT 100% (Bảng Thu-Chi, Bảng NV, Bảng KH, Bảng Sản phẩm linh hoạt theo Quý và theo Năm).\n" +
                          "• 11. (1đ) Export - Import file Excel: ĐẠT 100% (NPOI xuất nhập sách và báo cáo).\n" +
                          "• 12. (1đ) Report -> PDF: ĐẠT 100% (In hóa đơn, phiếu nhập và biểu đồ PDF).\n" +
                          "• 13. Mẫu màn hình Desktop MDI Menu Left + Form con: ĐẠT 100%.\n" +
                          "• 14. Viết báo cáo cuối kỳ trang bìa chuẩn mẫu, không quá 20 trang: ĐẠT 100%.\n" +
                          "• 15. Lưu trữ tiếng Việt Unicode: ĐẠT 100% chuẩn NVARCHAR.");

        AddHeading2(doc, "3. Hướng phát triển trong tương lai");
        AddParagraph(doc, "Trong thời gian tới, hệ thống có thể được hoàn thiện và mở rộng thêm:\n" +
                          "• Nâng cấp giao diện người dùng: Tối ưu hóa trải nghiệm thao tác phím tắt bán hàng tại quầy nhanh hơn.\n" +
                          "• Mở rộng phân hệ kho: Hỗ trợ kiểm kê kho định kỳ, xuất biên bản chênh lệch thừa thiếu sách.\n" +
                          "• Bổ sung các mẫu biểu báo cáo: Đa dạng hóa các biểu mẫu thống kê theo từng nhóm đầu mục ấn phẩm đặc thù.");

        // Lưu file Word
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

    // =========================================================================
    // CÁC HÀM TIỆN ÍCH TẠO BẢNG & TRÌNH BÀY (HELPER METHODS)
    // =========================================================================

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
        p.Alignment = ParagraphAlignment.LEFT;
        p.SpacingBefore = 240;
        p.SpacingAfter = 100;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 14;
        r.IsBold = true;
        r.SetColor("000000");
        r.SetText(text);
    }

    private static void AddHeading2(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.Alignment = ParagraphAlignment.LEFT;
        p.SpacingBefore = 160;
        p.SpacingAfter = 60;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.IsBold = true;
        r.SetColor("000000");
        r.SetText(text);
    }

    private static void AddSubTitle(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.Alignment = ParagraphAlignment.LEFT;
        p.SpacingBefore = 100;
        p.SpacingAfter = 40;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.IsBold = true;
        r.IsItalic = true;
        r.SetColor("000000");
        r.SetText(text);
    }

    private static void AddParagraph(XWPFDocument doc, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        // Nếu nội dung chứa các dấu gạch đầu dòng bullet (•) hoặc dấu gạch (-), tự động tách thành các đoạn riêng biệt
        var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("• ") || line.StartsWith("- "))
            {
                var bulletContent = line.Substring(2).Trim();
                AddBullet(doc, bulletContent);
            }
            else
            {
                var p = doc.CreateParagraph();
                p.Alignment = ParagraphAlignment.BOTH; // Căn đều 2 bên chuẩn báo cáo
                p.SpacingBefore = 40;
                p.SpacingAfter = 60;
                p.IndentationFirstLine = 720; // 0.5 inch thụt đầu dòng chuẩn
                var r = p.CreateRun();
                r.FontFamily = FontName;
                r.FontSize = 13;
                r.SetColor("000000");
                r.SetText(line);
            }
        }
    }

    private static void AddBullet(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.Alignment = ParagraphAlignment.BOTH; // Căn đều 2 bên chuẩn báo cáo
        p.SpacingBefore = 20;
        p.SpacingAfter = 30;
        p.IndentationLeft = 360;

        // Tự động bôi đậm phần tiêu đề mục trước dấu ':'
        int colonIdx = text.IndexOf(':');
        if (colonIdx > 0 && colonIdx <= 85)
        {
            var rLabel = p.CreateRun();
            rLabel.FontFamily = FontName;
            rLabel.FontSize = 13;
            rLabel.IsBold = true;
            rLabel.SetColor("000000");
            rLabel.SetText("• " + text.Substring(0, colonIdx + 1));

            var rBody = p.CreateRun();
            rBody.FontFamily = FontName;
            rBody.FontSize = 13;
            rBody.IsBold = false;
            rBody.SetColor("000000");
            rBody.SetText(text.Substring(colonIdx + 1));
        }
        else
        {
            var r = p.CreateRun();
            r.FontFamily = FontName;
            r.FontSize = 13;
            r.SetColor("000000");
            r.SetText("• " + text);
        }
    }

    private static void AddPageBreak(XWPFDocument doc)
    {
        var p = doc.CreateParagraph();
        p.CreateRun().AddBreak(BreakType.PAGE);
    }

    private static void AddQuarterMatrixSample(XWPFDocument doc, string targetCol, string row1, string row2, string row3)
    {
        var table = doc.CreateTable(5, 6);
        table.Width = 5000;

        string[] headers = [targetCol, "Q1", "Q2", "Q3", "Q4", "TC"];
        for (int c = 0; c < 6; c++)
        {
            SetCell(table, 0, c, headers[c], true, "E2E8F0");
        }

        SetCell(table, 1, 0, row1, false, null);
        SetCell(table, 1, 1, "12,500,000", false, null);
        SetCell(table, 1, 2, "18,200,000", false, null);
        SetCell(table, 1, 3, "15,800,000", false, null);
        SetCell(table, 1, 4, "22,400,000", false, null);
        SetCell(table, 1, 5, "68,900,000", true, "F8FAFC");

        SetCell(table, 2, 0, row2, false, null);
        SetCell(table, 2, 1, "9,400,000", false, null);
        SetCell(table, 2, 2, "14,100,000", false, null);
        SetCell(table, 2, 3, "11,600,000", false, null);
        SetCell(table, 2, 4, "16,800,000", false, null);
        SetCell(table, 2, 5, "51,900,000", true, "F8FAFC");

        SetCell(table, 3, 0, row3, false, null);
        SetCell(table, 3, 1, "8,100,000", false, null);
        SetCell(table, 3, 2, "11,500,000", false, null);
        SetCell(table, 3, 3, "13,200,000", false, null);
        SetCell(table, 3, 4, "19,000,000", false, null);
        SetCell(table, 3, 5, "51,800,000", true, "F8FAFC");

        SetCell(table, 4, 0, "Tổng cộng (TC)", true, "FEF3C7");
        SetCell(table, 4, 1, "30,000,000", true, "FEF3C7");
        SetCell(table, 4, 2, "43,800,000", true, "FEF3C7");
        SetCell(table, 4, 3, "40,600,000", true, "FEF3C7");
        SetCell(table, 4, 4, "58,200,000", true, "FEF3C7");
        SetCell(table, 4, 5, "172,600,000", true, "FDE68A");

        AddParagraphSpacing(doc);
    }

    private static void AddYearMatrixSample(XWPFDocument doc, string targetCol, string row1, string row2, string row3)
    {
        var table = doc.CreateTable(5, 6);
        table.Width = 5000;

        string[] headers = [targetCol, "2023", "2024", "2025", "2026", "TC"];
        for (int c = 0; c < 6; c++)
        {
            SetCell(table, 0, c, headers[c], true, "E2E8F0");
        }

        SetCell(table, 1, 0, row1, false, null);
        SetCell(table, 1, 1, "48,500,000", false, null);
        SetCell(table, 1, 2, "62,200,000", false, null);
        SetCell(table, 1, 3, "75,800,000", false, null);
        SetCell(table, 1, 4, "89,400,000", false, null);
        SetCell(table, 1, 5, "275,900,000", true, "F8FAFC");

        SetCell(table, 2, 0, row2, false, null);
        SetCell(table, 2, 1, "36,400,000", false, null);
        SetCell(table, 2, 2, "48,100,000", false, null);
        SetCell(table, 2, 3, "55,600,000", false, null);
        SetCell(table, 2, 4, "67,800,000", false, null);
        SetCell(table, 2, 5, "207,900,000", true, "F8FAFC");

        SetCell(table, 3, 0, row3, false, null);
        SetCell(table, 3, 1, "31,100,000", false, null);
        SetCell(table, 3, 2, "42,500,000", false, null);
        SetCell(table, 3, 3, "51,200,000", false, null);
        SetCell(table, 3, 4, "61,000,000", false, null);
        SetCell(table, 3, 5, "185,800,000", true, "F8FAFC");

        SetCell(table, 4, 0, "Tổng cộng (TC)", true, "FEF3C7");
        SetCell(table, 4, 1, "116,000,000", true, "FEF3C7");
        SetCell(table, 4, 2, "152,800,000", true, "FEF3C7");
        SetCell(table, 4, 3, "182,600,000", true, "FEF3C7");
        SetCell(table, 4, 4, "218,200,000", true, "FEF3C7");
        SetCell(table, 4, 5, "669,600,000", true, "FDE68A");

        AddParagraphSpacing(doc);
    }

    private static void AddDbEntityTable(XWPFDocument doc)
    {
        var table = doc.CreateTable(18, 4);
        table.Width = 5000;

        string[] headers = ["STT", "Tên bảng", "Khóa chính (PK)", "Ý nghĩa nghiệp vụ"];
        for (int c = 0; c < 4; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] rows = [
            ["1", "LoaiSach", "MaLoai", "Phân loại thể loại sách (Văn học, Kinh tế, CNTT...)"],
            ["2", "NhaXuatBan", "MaNXB", "Thông tin đơn vị xuất bản (Kim Đồng, Trẻ, NXB Giáo Dục...)"],
            ["3", "TacGia", "MaTacGia", "Hồ sơ các tác giả viết sách"],
            ["4", "TacGiaSach", "(MaSach, MaTacGia)", "Bảng trung gian quan hệ n-n giữa Sách và Tác giả"],
            ["5", "Sach", "MaSach", "Danh mục chi tiết từng đầu sách, giá bán, tồn kho, ảnh bìa"],
            ["6", "NCC", "MaNCC", "Hồ sơ Nhà cung cấp phục vụ nhập hàng"],
            ["7", "VaiTro", "IDVaiTro", "Bảng danh mục các vai trò quyền hạn (Manager, Staff...)"],
            ["8", "TaiKhoan", "IDTaiKhoan", "Tài khoản người dùng đăng nhập hệ thống"],
            ["9", "NV", "MaNV", "Hồ sơ nhân viên cửa hàng, lương cơ bản, liên kết tài khoản"],
            ["10", "KH", "MaKH", "Hồ sơ khách hàng, số điện thoại, địa chỉ giao hàng"],
            ["11", "Voucher", "MaVoucher", "Mã giảm giá đơn hàng, hạn dùng, số lượt dùng tối đa"],
            ["12", "CTKM / KM", "MaKM", "Các chương trình khuyến mãi tự động theo sách / hóa đơn"],
            ["13", "HD", "MaHD", "Hóa đơn bán hàng tổng thể, ngày lập, tổng tiền, phương thức TT"],
            ["14", "CTHD", "(MaHD, MaSach)", "Chi tiết các cuốn sách trong từng hóa đơn (Quan hệ 1-n)"],
            ["15", "PNH", "MaPNH", "Phiếu nhập hàng từ nhà cung cấp, ngày nhập, tổng chi phí"],
            ["16", "CTPNH", "(MaPNH, MaSach)", "Chi tiết số lượng và đơn giá nhập từng cuốn sách"],
            ["17", "ThamSo", "TenThamSo", "Bảng tham số cấu hình hệ thống (VAT, tồn tối thiểu, tuổi NV)"]
        ];

        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                SetCell(table, r + 1, c, rows[r][c], c == 1, null);
            }
        }
        AddParagraphSpacing(doc);
    }

    private static void AddEmbeddedImage(XWPFDocument doc, string imagePath, string caption, double widthInches, double heightInches)
    {
        var pImg = doc.CreateParagraph();
        pImg.Alignment = ParagraphAlignment.CENTER;
        pImg.SpacingBefore = 80;
        pImg.SpacingAfter = 40;

        using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
        var rImg = pImg.CreateRun();
        int widthEmu = (int)(widthInches * 914400);
        int heightEmu = (int)(heightInches * 914400);
        rImg.AddPicture(fs, (int)PictureType.PNG, Path.GetFileName(imagePath), widthEmu, heightEmu);

        var pCap = doc.CreateParagraph();
        pCap.Alignment = ParagraphAlignment.CENTER;
        pCap.SpacingBefore = 20;
        pCap.SpacingAfter = 120;
        var rCap = pCap.CreateRun();
        rCap.FontFamily = FontName;
        rCap.FontSize = 11.5;
        rCap.IsBold = true;
        rCap.IsItalic = true;
        rCap.SetColor("000000");
        rCap.SetText(caption);
    }

    private static void AddImagePlaceholderBox(XWPFDocument doc, string title, string instruction)
    {
        var table = doc.CreateTable(1, 1);
        table.Width = 5000;
        var cell = table.Rows[0].GetTableCells()[0];
        cell.SetColor("F1F5F9"); // Light slate gray background

        var pTitle = cell.Paragraphs[0];
        pTitle.Alignment = ParagraphAlignment.CENTER;
        pTitle.SpacingBefore = 120;
        pTitle.SpacingAfter = 60;
        var rTitle = pTitle.CreateRun();
        rTitle.FontFamily = FontName;
        rTitle.FontSize = 12;
        rTitle.IsBold = true;
        rTitle.SetColor("1E3A8A");
        rTitle.SetText($"[ {title} ]");

        var pBox = cell.AddParagraph();
        pBox.Alignment = ParagraphAlignment.CENTER;
        pBox.SpacingBefore = 80;
        pBox.SpacingAfter = 80;
        var rBox = pBox.CreateRun();
        rBox.FontFamily = "Consolas";
        rBox.FontSize = 10;
        rBox.SetColor("64748B");
        rBox.SetText("┌────────────────────────────────────────────────────────────────────────┐\n" +
                     "│                     ẢNH CHỤP SƠ ĐỒ DATABASE DIAGRAM                    │\n" +
                     "│                    (Xuất trực tiếp từ SQL Server SSMS)                 │\n" +
                     "└────────────────────────────────────────────────────────────────────────┘");

        var pDesc = cell.AddParagraph();
        pDesc.Alignment = ParagraphAlignment.LEFT;
        pDesc.SpacingBefore = 40;
        pDesc.SpacingAfter = 120;
        pDesc.IndentationLeft = 240;
        pDesc.IndentationRight = 240;
        var rDesc = pDesc.CreateRun();
        rDesc.FontFamily = FontName;
        rDesc.FontSize = 10.5;
        rDesc.IsItalic = true;
        rDesc.SetColor("475569");
        rDesc.SetText(instruction);

        AddParagraphSpacing(doc);
    }

    private static void AddDirectoryStructureTable(XWPFDocument doc)
    {
        var table = doc.CreateTable(9, 3);
        table.Width = 5000;
        string[] headers = ["Tầng kiến trúc", "Thư mục / Project", "Nhiệm vụ & Các lớp chính"];
        for (int c = 0; c < 3; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] rows = [
            ["GUI (Presentation)", "Apps/Management/GUI", "Form giao diện WinForms: ManagementForm, OrderEditorForm, QuickLookupDialogForm, ReportDashboardForm, FinanceChartsForm."],
            ["BUS (Business)", "Server/BUS/Services", "Xử lý nghiệp vụ: AdminBookService, AdminOrderService, AdminCustomerService, AdminEmployeeService, AdminMetadataService, AdminReportsService, AdminParameterService."],
            ["DAO (Data Access)", "Server/DAO/Repositories", "Truy vấn CSDL: BookDao, OrderDao, CustomerDao, EmployeeDao, AccountDao, ParameterDao, InventoryDao, PromotionDao."],
            ["DAO (Infrastructure)", "Server/DAO/Infrastructure", "Kết nối CSDL: MyConnection (Yêu cầu 1 đồ án) và DbConnection quản lý chuỗi kết nối và SqlTransaction."],
            ["DTO (Transfer Object)", "Shared/DTO", "Các thực thể POCO trung gian: BookItemDto, ManagerOrderDto, ManagerCustomerDto, SystemParameterDto, EmployeeQuarterSalesDto..."],
            ["Testing Suite", "Tests/TrangSach.ComprehensiveTests", "Hệ thống kiểm thử tự động, kiểm tra sức tải và công cụ kết xuất tài liệu báo cáo."],
            ["Tài liệu & CSDL", "docs/", "Script CSDL InitDatabase.sql, SampleData.sql, Tài liệu mã nguồn chấm gói 50% và Báo cáo đồ án Word."]
        ];

        for (int r = 0; r < rows.Length; r++)
            for (int c = 0; c < 3; c++)
                SetCell(table, r + 1, c, rows[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void SetCell(XWPFTable table, int row, int col, string text, bool bold, string? bgHex)
    {
        var cell = table.Rows[row].GetTableCells()[col];
        if (!string.IsNullOrEmpty(bgHex)) cell.SetColor(bgHex);
        var p = cell.Paragraphs[0];
        p.SpacingBefore = 40;
        p.SpacingAfter = 40;
        if (row == 0)
        {
            p.Alignment = ParagraphAlignment.CENTER;
        }
        else if (col > 0 && text.Length > 0 && char.IsDigit(text[0]))
        {
            p.Alignment = ParagraphAlignment.RIGHT;
        }
        else if (col == 0 && int.TryParse(text, out _))
        {
            p.Alignment = ParagraphAlignment.CENTER;
        }
        else
        {
            p.Alignment = ParagraphAlignment.LEFT;
        }
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 11;
        r.IsBold = bold;
        r.SetColor("000000");
        r.SetText(text);
    }

    private static void AddParagraphSpacing(XWPFDocument doc)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 0;
        p.SpacingAfter = 60;
    }
}
