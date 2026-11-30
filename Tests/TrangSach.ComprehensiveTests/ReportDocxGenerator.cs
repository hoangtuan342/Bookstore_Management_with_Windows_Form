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
        AddBullet(doc, "Cài đặt bộ giải thuật tìm kiếm nâng cao đa trường với biểu thức logic (AND, OR, NOT, so sánh số học >, >=, <, <=, !=) và giải thuật lọc danh sách trên cấu trúc ArrayList tại tầng nghiệp vụ BUS.");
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
        AddParagraph(doc, "Cơ sở dữ liệu của hệ thống được đặt tên là TrangSachDb, được thiết kế và triển khai trên hệ quản trị Microsoft SQL Server. Mô hình dữ liệu bao gồm 17 bảng quan hệ chính, được phân chia thành 4 nhóm nghiệp vụ rõ ràng, tuân thủ nghiêm ngặt các dạng chuẩn hóa cơ sở dữ liệu để loại bỏ dư thừa và dị thường cập nhật (Update/Insert/Delete Anomaly).");

        AddHeading2(doc, "1. Sơ đồ thực thể và Danh mục các bảng CSDL");
        AddParagraph(doc, "Toàn bộ hệ thống cơ sở dữ liệu gồm các bảng sau:");

        // Bảng tổng hợp các thực thể CSDL
        AddDbEntityTable(doc);

        AddHeading2(doc, "2. Từ điển dữ liệu chi tiết các bảng trọng tâm (Data Dictionary)");
        AddParagraph(doc, "Dưới đây là đặc tả chi tiết cấu trúc các cột, kiểu dữ liệu và ràng buộc của các bảng nòng cốt trong hệ thống:");

        AddSubTitle(doc, "a. Bảng Sách (dbo.Sach) - Quản lý thông tin đầu sách:");
        AddTableSachSpec(doc);

        AddSubTitle(doc, "b. Bảng Hóa Đơn (dbo.HD) & Chi Tiết Hóa Đơn (dbo.CTHD) - Quan hệ 1-n:");
        AddTableHdSpec(doc);
        AddSubTitle(doc, "Chi tiết các mặt hàng trong Hóa Đơn (dbo.CTHD):");
        AddTableCthdSpec(doc);

        AddSubTitle(doc, "c. Bảng Phiếu Nhập Hàng (dbo.PNH) & Chi Tiết Phiếu Nhập (dbo.CTPNH):");
        AddTablePnhSpec(doc);
        AddSubTitle(doc, "Chi tiết các mặt hàng trong Phiếu Nhập Hàng (dbo.CTPNH):");
        AddTableCtpnhSpec(doc);

        AddSubTitle(doc, "d. Bảng Khách Hàng (dbo.KH) & Bảng Nhân Viên (dbo.NV):");
        AddTableKhSpec(doc);
        AddTableNvSpec(doc);

        AddSubTitle(doc, "e. Bảng Tài Khoản (dbo.TaiKhoan) & Bảng Vai Trò (dbo.VaiTro):");
        AddTableTaiKhoanSpec(doc);
        AddTableVaiTroSpec(doc);

        AddSubTitle(doc, "f. Bảng Voucher Khuyến Mãi (dbo.Voucher) & Bảng Thể Loại (dbo.LoaiSach):");
        AddTableVoucherSpec(doc);
        AddTableLoaiSachSpec(doc);

        AddSubTitle(doc, "g. Bảng Nhà Xuất Bản (dbo.NhaXuatBan) & Bảng Tác Giả (dbo.TacGia, dbo.TacGiaSach):");
        AddTableNxbSpec(doc);
        AddTableTacGiaSpec(doc);

        AddSubTitle(doc, "h. Bảng Tham Số Hệ Thống (dbo.ThamSo) - Đáp ứng Yêu cầu 9 Đồ án:");
        AddTableThamSoSpec(doc);

        AddHeading2(doc, "3. Quy tắc toàn vẹn và Ràng buộc nghiệp vụ (Constraints & Triggers/Transactions)");
        AddParagraph(doc, "Để đảm bảo dữ liệu luôn nhất quán trong mọi tình huống giao dịch:");
        AddBullet(doc, "Ràng buộc duy nhất (Unique Constraints): Đảm bảo tính duy nhất tuyệt đối cho MaSach, MaKH, MaNV, MaHD, MaPNH, MaVoucher cũng như TenDangNhap và Email trong bảng TaiKhoan.");
        AddBullet(doc, "Ràng buộc kiểm tra (Check Constraints): Đơn giá bán (DGBan > 0), Số lượng tồn kho (SLCo >= 0), Phần trăm giảm giá (0 <= PhanTramGiam <= 100), Mức lương cơ bản (LuongCB >= 0).");
        AddBullet(doc, "Ràng buộc khóa ngoại (Foreign Key Constraints): Thiết lập quan hệ cha - con giữa Sach với LoaiSach và NhaXuatBan; giữa CTHD với HD và Sach; giữa CTPNH với PNH và Sach. Áp dụng quy tắc NO ACTION hoặc CASCADE có kiểm soát để ngăn chặn việc xóa các thực thể đang có giao dịch phát sinh.");

        // =========================================================================
        // PHẦN III: CÁC CHỨC NĂNG CHÍNH VÀ CÔNG THỨC TÍNH TOÁN
        // =========================================================================
        AddHeading1(doc, "III. CÁC CHỨC NĂNG CHÍNH VÀ CÔNG THỨC TÍNH TOÁN");
        AddParagraph(doc, "Phần này thuyết minh chi tiết từng chức năng nghiệp vụ của hệ thống theo 4 nội dung chuẩn hóa: a. Giới thiệu chức năng, b. Thành phần trên Form giao diện, c. Thuyết minh công thức tính toán và d. Xác định Đầu vào, Đầu ra, Xử lý tính toán của các hàm nghiệp vụ.");

        // CHỨC NĂNG 1
        AddHeading2(doc, "1. Chức năng Quản lý Bán hàng & Lập Hóa đơn (Form Main - Sub 1-n)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Đây là phân hệ cốt lõi của phần mềm, phục vụ quá trình bán hàng trực tiếp tại quầy hoặc tạo đơn đặt trước. Cho phép nhân viên chọn khách hàng, chọn nhân viên lập đơn, thêm nhiều đầu sách vào giỏ hàng chi tiết, tự động kiểm tra lượng tồn trong kho, áp dụng mã voucher giảm giá, chọn phương thức thanh toán và lưu dữ liệu đồng thời vào 2 bảng HD và CTHD trong cùng một SqlTransaction an toàn.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• Form Danh sách (Master-Detail): DataGridView phía trên hiển thị danh sách hóa đơn (Mã HĐ, Khách hàng, Ngày tạo, Tổng tiền, Trạng thái đơn, Trạng thái thanh toán). DataGridView phía dưới hiển thị chi tiết các cuốn sách của hóa đơn được chọn (Tên sách, Đơn giá, Số lượng, Thành tiền). Khi click vào 1 dòng hóa đơn, sự kiện SelectionChanged lập tức nạp danh sách 'n' dòng sản phẩm tương ứng.\n" +
                          "• Form Lập đơn (OrderEditorForm): ComboBox Khách hàng kèm nút ba chấm [...] tra cứu nhanh; ComboBox Nhân viên lập đơn; TextBox Số điện thoại, Địa chỉ giao hàng; ComboBox Phương thức thanh toán (COD / Chuyển khoản); ComboBox Trạng thái thanh toán (Chưa thanh toán / Đã thanh toán / Chờ xác nhận CK); ComboBox Sách kèm nút ba chấm [...] tra cứu; NumericUpDown Số lượng; DataGridView danh sách chi tiết đơn; Nút Lưu đơn hàng; Nút Hủy.");
        AddParagraph(doc, "c. Thuyết minh công thức tính toán:\n" +
                          "• Thành tiền từng cuốn sách trong hóa đơn:  ThanhTien_dong = SoLuong × DonGiaBan\n" +
                          "• Tổng tiền hàng trước giảm:               TongTienHang = ∑ (SoLuong_i × DonGiaBan_i)\n" +
                          "• Số tiền chiết khấu từ Voucher:          TienGiamGia = TongTienHang × (PhanTramGiam / 100)\n" +
                          "• Tổng tiền thanh toán cuối cùng:          ThanhToan = TongTienHang - TienGiamGia + PhiVanChuyen\n" +
                          "• Tự động trừ tồn kho (Yêu cầu 6.a):      SoLuongTon_moi = SoLuongTon_cu - SoLuongBan  (Khi tạo đơn hàng)\n" +
                          "• Tự động hoàn kho (Rollback Stock):       SoLuongTon_moi = SoLuongTon_cu + SoLuongBan  (Khi hủy đơn hàng)");
        AddParagraph(doc, "d. Đặc tả hàm nghiệp vụ nòng cốt (Tầng DAO & BUS):\n" +
                          "• Tên hàm: OrderDao.InsertOrder(string orderId, DateTime createdAt, string? customerId, string? employeeId, string? voucherId, decimal subtotal, decimal discount, decimal shippingFee, decimal total, string paymentMethod, string paymentStatus, string orderStatus, string shippingAddress, string receiverPhone, List<OrderItemCommandDto> items)\n" +
                          "• Đầu vào: Mã đơn hàng (string), Thời gian tạo (DateTime), Mã khách (string), Mã nhân viên (string), Mã voucher (string), Tiền hàng (decimal), Giảm giá (decimal), Phí ship (decimal), Tổng tiền (decimal), Hình thức TT, Trạng thái đơn, Danh sách mặt hàng (List<OrderItemCommandDto>).\n" +
                          "• Xử lý: Khởi tạo SqlTransaction từ DbConnection.Open(); Chạy lệnh INSERT vào bảng HD; Duyệt từng phần tử trong danh sách items để INSERT vào CTHD; Thực thi câu lệnh UPDATE Sach SET SLCo = SLCo - @qty WHERE MaSach = @bookId; Kiểm tra nếu số lượng tồn < 0 thì thực hiện tran.Rollback() và ném ngoại lệ InvalidOperationException; Nếu thành công gọi tran.Commit().\n" +
                          "• Đầu ra: Không trả về (void) hoặc throw Exception nếu có lỗi.");

        // CHỨC NĂNG 2
        AddHeading2(doc, "2. Chức năng Nút [...] Tra cứu thông tin & Truyền dữ liệu bằng biến Static");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Đáp ứng trực tiếp Yêu cầu 4 trong Đề án: 'Tạo nút [...] hỗ trợ tìm kiếm -> lấy thông tin -> điền form: sử dụng biến static'. Chức năng cho phép nhân viên tại màn hình lập hóa đơn khi không nhớ chính xác Mã KH hoặc Mã Sách có thể bấm nút [...] để mở hộp thoại tra cứu trực quan, tìm kiếm nhanh và chọn để hệ thống tự động điền ngược dữ liệu về Form chính.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• Form con (QuickLookupDialogForm): TextBox ô tìm kiếm đa năng phía trên; DataGridView hiển thị danh sách kết quả; Nút 'Chọn' (btnSelect) và Nút 'Đóng' (btnCancel).\n" +
                          "• Cấu trúc biến Static trên Form con:\n" +
                          "   public static string? SelectedId { get; set; }\n" +
                          "   public static string? SelectedName { get; set; }\n" +
                          "   public static string? SelectedExtra { get; set; }");
        AddParagraph(doc, "c. Thuyết minh cách thức hoạt động & Truyền dữ liệu Static:\n" +
                          "• Bước 1: Người dùng nhấn nút [...] cạnh ô Khách hàng hoặc ô Sách trên Form OrderEditorForm.\n" +
                          "• Bước 2: Form cha tạo DataTable dữ liệu nguồn và khởi tạo QuickLookupDialogForm, gọi dlg.ShowDialog(this).\n" +
                          "• Bước 3: Người dùng nhập từ khóa vào ô tìm kiếm, DataView.RowFilter lọc dữ liệu tức thời. Người dùng nhấp đúp chuột hoặc chọn dòng rồi bấm 'Chọn'.\n" +
                          "• Bước 4: Sự kiện DoSelect gán giá trị Mã vào QuickLookupDialogForm.SelectedId, Tên vào QuickLookupDialogForm.SelectedName, SĐT/Đơn giá vào QuickLookupDialogForm.SelectedExtra rồi đóng Form con.\n" +
                          "• Bước 5: Form cha kiểm tra dlg.DialogResult == DialogResult.OK, truy xuất trực tiếp các biến static QuickLookupDialogForm.SelectedId để gán ComboBox.SelectedValue và điền TextBox Số điện thoại, Địa chỉ.");
        AddParagraph(doc, "d. Đặc tả hàm thực thi:\n" +
                          "• Tên hàm: QuickLookupDialogForm.DoSelect(string idCol, string nameCol, string? extraCol)\n" +
                          "• Đầu vào: Tên cột Mã (idCol), Tên cột Tên (nameCol), Tên cột thông tin phụ (extraCol).\n" +
                          "• Xử lý: Lấy dòng được chọn từ DataGridView.CurrentRow; Trích xuất giá trị các cột; Gán vào 3 thuộc tính static; Đặt DialogResult = DialogResult.OK; Gọi Close().\n" +
                          "• Đầu ra: Cập nhật trạng thái các biến static để form gọi sử dụng.");

        // CHỨC NĂNG 3
        AddHeading2(doc, "3. Chức năng Quản lý Nhập hàng & Phiếu nhập kho (PNH - CTPNH)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Quản lý việc mua sách số lượng lớn từ các Nhà cung cấp (NXB Trẻ, Kim Đồng, Nhã Nam...). Cho phép tạo phiếu nhập hàng, quản lý danh sách chi tiết các cuốn sách nhập và tự động gia tăng số lượng tồn trong kho khi nhập hàng hoàn tất.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• ComboBox Nhà cung cấp, ComboBox Nhân viên phụ trách nhập kho, DateTimePicker Ngày nhập, DataGridView danh sách chi tiết mặt hàng nhập (Mã sách, Tên sách, Đơn vị tính, Số lượng nhập, Đơn giá nhập, Thành tiền), TextBox Tổng chi phí phiếu nhập.");
        AddParagraph(doc, "c. Thuyết minh công thức tính toán:\n" +
                          "• Thành tiền dòng sách nhập:        ThanhTienNhap = SoLuongNhap × DonGiaNhap\n" +
                          "• Tổng tiền phiếu nhập kho:         TongChiPhiNhap = ∑ (SoLuongNhap_i × DonGiaNhap_i)\n" +
                          "• Tự động tăng tồn kho (Yêu cầu 6.b): SoLuongTon_moi = SoLuongTon_cu + SoLuongNhap");
        AddParagraph(doc, "d. Đặc tả hàm nghiệp vụ:\n" +
                          "• Tên hàm: InventoryDao.InsertReceipt(string receiptId, DateTime createdAt, string supplierId, string? employeeId, decimal totalAmount, List<ReceiptLineCommandDto> items)\n" +
                          "• Đầu vào: Mã phiếu nhập, Ngày tạo, Mã NCC, Mã NV, Tổng tiền, Danh sách mặt hàng.\n" +
                          "• Xử lý: Mở SqlTransaction; INSERT vào bảng PNH; Lặp duyệt INSERT CTPNH; Thực thi UPDATE Sach SET SLCo = SLCo + @qty WHERE MaSach = @bookId; Commit giao dịch.\n" +
                          "• Đầu ra: Ghi nhận phiếu nhập thành công và cập nhật tồn kho tức thì.");

        // CHỨC NĂNG 4
        AddHeading2(doc, "4. Chức năng Quản lý Danh mục Sách & Ràng buộc Xóa / Ẩn");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Hiển thị danh sách ấn phẩm, hỗ trợ tìm kiếm theo tiêu đề, tác giả, thể loại. Cho phép Thêm sách mới, Sửa thông tin giá bán/tác giả/hình ảnh, Ẩn sách (ngừng kinh doanh) và Xóa sách có kiểm tra ràng buộc giao dịch.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• Form Danh sách (BooksPageForm): Bảng DataGridView hiển thị danh mục sách kèm cột hình ảnh bìa sách; Thanh công cụ tìm kiếm; ComboBox lọc thể loại; Nút Thêm mới; Nút Sửa; Nút Đổi trạng thái Ẩn/Hiện; Nút Xóa; Nút Xuất Excel; Nút Nhập Excel.\n" +
                          "• Form Biên tập (BookEditDialog): Ô nhập Tên sách, ComboBox Thể loại, ComboBox NXB, TextBox chọn nhiều Tác giả, NumericUpDown Giá bán, TextBox ISBN, TextBox Đơn vị tính, TextBox Mô tả nội dung sách.");
        AddParagraph(doc, "c. Thuyết minh kiểm tra ràng buộc xóa sách (Integrity Business Rules):\n" +
                          "Trong kinh doanh, một mặt hàng khi đã phát sinh hóa đơn bán hàng hoặc phiếu nhập kho thì TUYỆT ĐỐI không được phép xóa cứng (Hard Delete) khỏi cơ sở dữ liệu vì sẽ gây lỗi mồ côi khóa ngoại (Foreign Key Orphan) và làm sai lệch lịch sử báo cáo tài chính. Do đó, hệ thống áp dụng cơ chế bảo vệ hai tầng:\n" +
                          "  - Nếu BookHasTransactions(bookId) == true: Hệ thống ngăn chặn thao tác xóa và hiển thị thông báo hướng dẫn người dùng sử dụng tính năng 'Ẩn sách' (Soft Delete / Ngừng kinh doanh).\n" +
                          "  - Nếu BookHasTransactions(bookId) == false (sách mới tạo chưa có phát sinh mua bán): Hệ thống cho phép xóa an toàn.");
        AddParagraph(doc, "d. Đặc tả hàm nghiệp vụ:\n" +
                          "• Tên hàm: AdminBookService.DeleteBook(string id)\n" +
                          "• Đầu vào: Mã sách cần xóa (string id).\n" +
                          "• Xử lý: Kiểm tra sách có tồn tại trong bộ nhớ RAM không; Gọi _dao.Catalog.BookHasTransactions(id) truy vấn EXISTS trong CTHD và CTPNH; Nếu có trả về lỗi; Nếu không gọi _dao.Catalog.DeleteBook(id) xóa khỏi bảng TacGiaSach và bảng Sach; Đồng bộ làm mới lại List<BookItemDto> trong RAM.\n" +
                          "• Đầu ra: Xóa thành công hoặc thông báo lỗi ràng buộc.");

        // CHỨC NĂNG 5
        AddHeading2(doc, "5. Chức năng Tìm kiếm trên ArrayList trong tầng Nghiệp vụ BUS");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Đáp ứng trực tiếp Yêu cầu 2 của Đồ án: 'Tìm kiếm trên ArrayList -> viết trong BUS'. Chức năng cài đặt giải thuật tìm kiếm trực tiếp trên cấu trúc dữ liệu mảng động không định kiểu ArrayList tại tầng BUS, tách biệt hoàn toàn khỏi tầng giao diện và không phụ thuộc vào câu lệnh truy vấn SQL.");
        AddParagraph(doc, "b. Thuyết minh giải thuật tìm kiếm tuần tự trên ArrayList:\n" +
                          "• Bước 1: Tầng BUS lấy danh sách sách hiện hành trong bộ nhớ cache RAM (_books).\n" +
                          "• Bước 2: Khởi tạo đối tượng ArrayList arrayList = new ArrayList(_books) và danh sách kết quả ArrayList results = new ArrayList().\n" +
                          "• Bước 3: Chuẩn hóa từ khóa tìm kiếm (cắt khoảng trắng, chuyển về dạng không phân biệt hoa thường).\n" +
                          "• Bước 4: Lặp duyệt foreach qua từng phần tử của ArrayList, ép kiểu sang BookItemDto và so khớp chuỗi (Contains) trên 4 trường: Tiêu đề sách, Mã sách, Tên thể loại, Tên tác giả.\n" +
                          "• Bước 5: Nếu khớp điều kiện, thêm đối tượng vào results và trả về cho tầng GUI nạp lên Grid.");
        AddParagraph(doc, "c. Đặc tả hàm nghiệp vụ:\n" +
                          "• Tên hàm: AdminBookService.SearchBooksByArrayList(string keyword)\n" +
                          "• Đầu vào: Từ khóa tìm kiếm dạng chuỗi (string keyword).\n" +
                          "• Xử lý: Duyệt mảng ArrayList tuần tự O(n) trên bộ nhớ RAM.\n" +
                          "• Đầu ra: Đối tượng System.Collections.ArrayList chứa các cuốn sách thỏa mãn.");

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
        AddHeading2(doc, "7. Chức năng Thống kê Doanh thu & Báo cáo Ma trận 4 Quý (Yêu cầu 10)");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Phân hệ báo cáo tài chính toàn diện đáp ứng trọn vẹn Yêu cầu 10 trong PDF với 3 bảng thống kê tiền tệ trực quan:\n" +
                          "  - Thống kê Tổng thu (Hóa đơn), Tổng chi (Phiếu nhập) và Lợi nhuận (Thu - Chi) theo khoảng thời gian tùy chọn (Từ ngày -> Đến ngày) và theo Tháng / Quý / Năm.\n" +
                          "  - Bảng thống kê Doanh thu Hóa đơn theo Nhân viên và 4 Quý (Q1..Q4, TC).\n" +
                          "  - Bảng thống kê Doanh thu Hóa đơn theo Khách hàng và 4 Quý (Q1..Q4, TC).\n" +
                          "  - Bảng thống kê Doanh thu Hóa đơn theo Sản phẩm và 4 Quý (Q1..Q4, TC).");
        AddParagraph(doc, "b. Cấu trúc hiển thị Ma trận Quý theo đúng hình vẽ đề bài (Trang 4 - 5 PDF):");

        AddSubTitle(doc, "• Bảng 1: Tổng tiền hóa đơn theo Nhân viên và Quý (Ma trận chuẩn):");
        AddQuarterMatrixSample(doc, "NV", "Nguyễn Văn An", "Trần Thị Bích", "Lê Hoàng Long");

        AddSubTitle(doc, "• Bảng 2: Tổng tiền hóa đơn theo Khách hàng và Quý (Ma trận chuẩn):");
        AddQuarterMatrixSample(doc, "KH", "Công ty Fahasa", "Nguyễn Minh Tuấn", "Trần Thu Hà");

        AddSubTitle(doc, "• Bảng 3: Tổng tiền hóa đơn theo Sản phẩm và Quý (Hóa đơn & CTHD):");
        AddQuarterMatrixSample(doc, "Sản phẩm", "Lập trình C# từ cơ bản đến nâng cao", "Học sâu và Trí tuệ nhân tạo", "Thiết kế CSDL SQL Server");

        AddParagraph(doc, "c. Thuyết minh công thức tính toán tài chính:\n" +
                          "• Doanh thu Quý:                DoanhThu_Qk = ∑ TongTien_HD (với Tháng thuộc Quý k)\n" +
                          "   - Quý 1: Tháng 1, 2, 3        - Quý 2: Tháng 4, 5, 6\n" +
                          "   - Quý 3: Tháng 7, 8, 9        - Quý 4: Tháng 10, 11, 12\n" +
                          "• Tổng cộng cả năm (TC):        TC_Dong = Q1 + Q2 + Q3 + Q4\n" +
                          "• Tổng cộng theo từng Quý:      TC_Cot_Qk = ∑ DoanhThu_Qk (của tất cả các dòng)\n" +
                          "• Lợi nhuận gộp ước tính:       LoiNhuan = TongThu (Doanh thu HD) - TongChi (Nhập hàng PNH)");

        // CHỨC NĂNG 8
        AddHeading2(doc, "8. Chức năng Xuất - Nhập Excel và Xuất Báo cáo PDF (Yêu cầu 11 & 12)");
        AddParagraph(doc, "• Xuất - Nhập Excel (1 điểm): Ứng dụng tích hợp thư viện NPOI cho phép xuất toàn bộ danh mục Sách, báo cáo tài chính hàng tháng/quý ra các định dạng file Excel chuẩn (.xlsx, .xls) và file văn bản (.csv). Hệ thống hỗ trợ đọc file Excel bên ngoài để nạp hàng loạt sách mới vào CSDL chỉ trong một thao tác.\n" +
                          "• Xuất PDF & In hóa đơn (1 điểm): Tích hợp tính năng xem trước bản in (PrintPreviewDialog) và in trực tiếp ra máy in hoặc kết xuất thành file PDF qua máy in ảo (Microsoft Print to PDF). Hỗ trợ in Hóa đơn bán lẻ cho khách, in Phiếu nhập kho giao nhận với nhà cung cấp và xuất toàn bộ 4 biểu đồ báo cáo tài chính ra tài liệu PDF chất lượng cao.");

        // CHỨC NĂNG 9
        AddHeading2(doc, "9. Chức năng Quản lý Nhân sự & Phân quyền Tài khoản Đăng nhập");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Phân hệ quản trị nhân sự cho phép Chủ cửa hàng (Manager) theo dõi hồ sơ nhân viên, ngày vào làm, chức vụ, bộ phận, mức lương cơ bản và tài khoản liên kết đăng nhập. Hệ thống triển khai cơ chế kiểm soát truy cập dựa trên vai trò (Role-Based Access Control - RBAC) nghiêm ngặt giữa Manager, Staff và Warehouse.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• DataGridView danh sách nhân viên; Ô tìm kiếm theo Mã NV, Họ tên, SĐT, Email; ComboBox lọc theo chức vụ và trạng thái làm việc (Đang làm việc / Đã nghỉ việc).\n" +
                          "• Form cập nhật thông tin nhân viên: Mã NV (tự sinh không trùng), Họ và tên, Ngày sinh (kiểm tra đủ tuổi lao động qua ThamSo 'TuoiToiThieuNhanVien'), Giới tính, Địa chỉ cư trú, Số điện thoại di động, Email, Lương cơ bản, ComboBox Vai trò và Nút cấp tài khoản hệ thống.");
        AddParagraph(doc, "c. Thuyết minh công thức và Quy tắc nghiệp vụ:\n" +
                          "• Kiểm tra tuổi hợp pháp:  TuoiNhanVien = Year(Today) - Year(NgaySinh) >= TuoiToiThieu (quy định trong dbo.ThamSo)\n" +
                          "• Mã hóa bảo mật tài khoản: Mật khẩu người dùng được băm (hash) kết hợp mã muối ngẫu nhiên (salt) chuẩn PBKDF2 / SHA-256 trước khi lưu xuống CSDL, ngăn chặn hoàn toàn nguy cơ lộ lọt thông tin khi bị sao chép dữ liệu.");
        AddParagraph(doc, "d. Đặc tả hàm thực thi:\n" +
                          "• Tên hàm: EmployeeDao.Insert(ManagerEmployeeDto dto) và AccountDao.CreateAccount(...)\n" +
                          "• Đầu vào: Thông tin hồ sơ nhân viên và DTO tài khoản.\n" +
                          "• Xử lý: Kiểm tra trùng mã NV, trùng Email, trùng Số điện thoại; Mở giao dịch SqlTransaction; Thêm bản ghi TaiKhoan; Thêm bản ghi NV; Commit giao dịch.\n" +
                          "• Đầu ra: Tạo mới nhân viên và cấp quyền truy cập phần mềm thành công.");

        // CHỨC NĂNG 10
        AddHeading2(doc, "10. Chức năng Quản lý Khách hàng & Tích lũy Điểm thưởng Thành viên");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Quản lý hồ sơ khách hàng thân thiết, lịch sử giao dịch và tích điểm thưởng sau mỗi lần mua sắm. Cửa hàng có thể phân hạng khách hàng (Thường, Bạc, Vàng, Kim Cương) để áp dụng các chính sách chiết khấu chăm sóc khách hàng tốt hơn.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• DataGridView danh sách khách hàng (Mã KH, Tên KH, Số điện thoại, Địa chỉ, Điểm tích lũy, Tổng chi tiêu, Hạng thành viên); Ô tìm kiếm đa năng; Nút Thêm mới; Nút Sửa; Nút Xuất Excel; Nút Xem lịch sử đơn mua hàng.");
        AddParagraph(doc, "c. Công thức tính lũy điểm thưởng:\n" +
                          "• Tỷ lệ quy đổi điểm (ThamSo):       1 Điểm = 10,000 VNĐ chi tiêu\n" +
                          "• Điểm thưởng cộng thêm:            DiemMoi = TongTienThanhToan / HeSoQuyDoi\n" +
                          "• Điểm tích lũy tổng cộng:          DiemHienTai = DiemCu + DiemMoi\n" +
                          "• Nâng hạng thành viên tự động:     >= 1,000 điểm: Bạc | >= 3,000 điểm: Vàng | >= 5,000 điểm: Kim Cương.");
        AddParagraph(doc, "d. Đặc tả hàm thực thi:\n" +
                          "• Tên hàm: CustomerDao.UpdateLoyaltyPoints(string customerId, int addedPoints)\n" +
                          "• Đầu vào: Mã khách hàng (customerId), Điểm số cộng thêm (addedPoints).\n" +
                          "• Xử lý: UPDATE KH SET DiemThuong = DiemThuong + @points WHERE MaKH = @id.\n" +
                          "• Đầu ra: Điểm thưởng được cập nhật tức thời sau khi thanh toán hóa đơn.");

        // CHỨC NĂNG 11
        AddHeading2(doc, "11. Chức năng Quản lý Chương trình Khuyến mãi & Mã giảm giá Voucher");
        AddParagraph(doc, "a. Giới thiệu chức năng:\n" +
                          "Cho phép nhà quản lý tạo các mã voucher giảm giá theo phần trăm hoặc theo số tiền cố định, giới hạn thời gian áp dụng (Từ ngày -> Đến ngày), giới hạn số lượt sử dụng tối đa và điều kiện giá trị đơn hàng tối thiểu.");
        AddParagraph(doc, "b. Các thành phần giao diện trên Form:\n" +
                          "• TextBox Mã Voucher, TextBox Tên chương trình, NumericUpDown Phần trăm giảm, NumericUpDown Giảm tối đa, NumericUpDown Đơn hàng tối thiểu, DateTimePicker Ngày bắt đầu, DateTimePicker Ngày kết thúc, NumericUpDown Số lượt phát hành, CheckBox Kích hoạt trạng thái.");
        AddParagraph(doc, "c. Thuật toán kiểm tra hợp lệ của Voucher khi thanh toán:\n" +
                          "• Bước 1: Kiểm tra mã voucher có tồn tại trong CSDL và Trạng thái == Đang áp dụng.\n" +
                          "• Bước 2: Kiểm tra thời gian:  NgayBatDau <= DateTime.Now <= NgayKetThuc.\n" +
                          "• Bước 3: Kiểm tra lượt dùng:   SoLuotDaDung < SoLuotToiDa.\n" +
                          "• Bước 4: Kiểm tra điều kiện:   TongTienDonHang >= DonHangToiThieu.\n" +
                          "• Bước 5: Nếu thỏa mãn, tính toán số tiền giảm: Giam = Min(TongTien * PhanTram / 100, GiamToiDa). Nếu không, thông báo lý do từ chối cụ thể.");

        // =========================================================================
        // PHẦN IV: HƯỚNG DẪN CÀI ĐẶT VÀ KIẾN TRÚC 3 LỚP
        // =========================================================================
        AddHeading1(doc, "IV. HƯỚNG DẪN CÀI ĐẶT VÀ KIẾN TRÚC 3 LỚP");

        AddHeading2(doc, "1. Kiến trúc phân lớp 3 tầng (3-Tier Architecture) và Sơ đồ tổ chức thư mục");
        AddParagraph(doc, "Hệ thống được thiết kế hoàn toàn theo mô hình phân lớp 3-Layer ver2, tuân thủ nguyên tắc độc lập và đơn trách nhiệm (Single Responsibility Principle):");
        AddBullet(doc, "Tầng Giao Diện (Presentation Layer - GUI): Project TrangSach.Management.GUI chịu trách nhiệm vẽ giao diện, tiếp nhận thao tác người dùng (sự kiện click nút, nhập ô, chọn dòng) và hiển thị kết quả. TUYỆT ĐỐI không chứa các câu lệnh SQL hay xử lý nghiệp vụ.");
        AddBullet(doc, "Tầng Nghiệp Vụ (Business Logic Layer - BUS): Project TrangSach.BUS đóng vai trò bộ não điều phối; thực hiện kiểm tra tính hợp lệ dữ liệu (Validation), kiểm tra ràng buộc nghiệp vụ (tồn kho, công nợ, chiết khấu), mã hóa băm mật khẩu, quản lý bộ nhớ đệm RAM (List<T>, ArrayList) và gọi DAO để đồng bộ xuống CSDL.");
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
                          "• 2. Tìm kiếm trên ArrayList trong BUS: ĐẠT 100% (Có SearchBooksByArrayList trong AdminBookService.BUS.cs).\n" +
                          "• 3. Form main-sub quan hệ 1-n (click 1 row hóa đơn -> n row chi tiết): ĐẠT 100% (Giao diện chuẩn Master-Detail).\n" +
                          "• 4. Tạo nút [...] tra cứu thông tin dùng biến static: ĐẠT 100% (Có QuickLookupDialogForm sử dụng SelectedId, SelectedName).\n" +
                          "• 5. Lưu ý tính duy nhất của dữ liệu (mã không trùng): ĐẠT 100%.\n" +
                          "• 6. Thay đổi số lượng tồn kho tự động (Bán hàng giảm, Nhập hàng tăng): ĐẠT 100% bằng SqlTransaction.\n" +
                          "• 7. Khóa các trường dữ liệu tính toán không cho nhập: ĐẠT 100% (ReadOnly / Enabled = false).\n" +
                          "• 8. Tìm kiếm nâng cao đa trường với biểu thức and, or, not, >, >=, <, <=, !=: ĐẠT 100%.\n" +
                          "• 9. Table tham số: ĐẠT 100% (Bảng ThamSo, ParameterDao, AdminParameterService).\n" +
                          "• 10. Thống kê 3 bảng (tiền) ma trận Quý (Q1..Q4, TC): ĐẠT 100% (Bảng Thu-Chi, Bảng NV, Bảng KH, Bảng Sản phẩm).\n" +
                          "• 11. (1đ) Export - Import file Excel: ĐẠT 100% (NPOI xuất nhập sách và báo cáo).\n" +
                          "• 12. (1đ) Report -> PDF: ĐẠT 100% (In hóa đơn, phiếu nhập và biểu đồ PDF).\n" +
                          "• 13. Mẫu màn hình Desktop MDI Menu Left + Form con: ĐẠT 100%.\n" +
                          "• 14. Viết báo cáo cuối kỳ trang bìa chuẩn mẫu, không quá 20 trang: ĐẠT 100%.\n" +
                          "• 15. Lưu trữ tiếng Việt Unicode: ĐẠT 100% chuẩn NVARCHAR.");

        AddHeading2(doc, "3. Hướng phát triển trong tương lai");
        AddParagraph(doc, "Trong thời gian tới, hệ thống có thể được mở rộng phát triển thêm các tính năng tiên tiến:\n" +
                          "• Tích hợp Cổng thanh toán trực tuyến: Kết nối API VietQR, MoMo, VNPay để quét mã QR thanh toán tự động xác nhận đơn hàng theo thời gian thực.\n" +
                          "• Mở rộng ứng dụng Web & Mobile: Tận dụng tầng nghiệp vụ BUS và tầng dữ liệu DAO đã được chuẩn hóa để cung cấp RESTful Web API cho ứng dụng bán sách trực tuyến trên Web (ASP.NET Core) và ứng dụng di động (Flutter/React Native).\n" +
                          "• Trí tuệ nhân tạo (AI): Áp dụng thuật toán gợi ý sách (Recommendation System) dựa trên lịch sử mua hàng của khách hàng để tối ưu doanh số bán kèm.");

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

    private static void AddSubTitle(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 100;
        p.SpacingAfter = 40;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.IsBold = true;
        r.IsItalic = true;
        r.SetColor("1E293B");
        r.SetText(text);
    }

    private static void AddParagraph(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 40;
        p.SpacingAfter = 60;
        p.IndentationFirstLine = 720; // 0.5 inch thụt đầu dòng chuẩn
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.SetColor("1F2937");
        r.SetText(text);
    }

    private static void AddBullet(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 20;
        p.SpacingAfter = 30;
        p.IndentationLeft = 360;
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 13;
        r.SetColor("1F2937");
        r.SetText("• " + text);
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

    private static void AddTableSachSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(10, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaSach", "NVARCHAR(20)", "NO", "PK", "Mã sách duy nhất (VD: S001, S002...)"],
            ["TenSach", "NVARCHAR(250)", "NO", "", "Tựa đề sách"],
            ["DGBan", "DECIMAL(18,2)", "NO", "", "Đơn giá bán ra của cuốn sách"],
            ["DonViTinh", "NVARCHAR(30)", "NO", "", "Đơn vị tính (Cuốn, Bộ, Tập)"],
            ["SLCo", "INT", "NO", "", "Số lượng tồn kho thực tế có thể bán"],
            ["MaLoai", "NVARCHAR(20)", "YES", "FK", "Khóa ngoại tham chiếu bảng LoaiSach"],
            ["MaNXB", "NVARCHAR(20)", "YES", "FK", "Khóa ngoại tham chiếu bảng NhaXuatBan"],
            ["Isbn", "NVARCHAR(30)", "YES", "", "Mã chuẩn quốc tế ISBN"],
            ["TrangThai", "NVARCHAR(30)", "NO", "", "Trạng thái kinh doanh (DangKinhDoanh / NgungKinhDoanh)"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableHdSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(10, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaHD", "NVARCHAR(20)", "NO", "PK", "Mã hóa đơn duy nhất (VD: HD001, HD002...)"],
            ["NgayTao", "DATETIME", "NO", "", "Thời điểm lập hóa đơn bán hàng"],
            ["MaKH", "NVARCHAR(20)", "YES", "FK", "Khóa ngoại tham chiếu bảng KH"],
            ["MaNV", "NVARCHAR(20)", "YES", "FK", "Khóa ngoại tham chiếu nhân viên lập đơn (NV)"],
            ["TongTien", "DECIMAL(18,2)", "NO", "", "Tổng tiền hàng trước khi áp dụng chiết khấu"],
            ["GiamGia", "DECIMAL(18,2)", "NO", "", "Số tiền được giảm giá theo voucher / KM"],
            ["ThanhTien", "DECIMAL(18,2)", "NO", "", "Số tiền thực tế khách hàng cần thanh toán"],
            ["PhuongThucTT", "NVARCHAR(50)", "NO", "", "Hình thức thanh toán (COD / Chuyển khoản)"],
            ["TrangThaiDon", "NVARCHAR(50)", "NO", "", "Trạng thái đơn (Pending, Confirmed, Completed, Cancelled)"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTablePnhSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(6, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaPNH", "NVARCHAR(20)", "NO", "PK", "Mã phiếu nhập hàng duy nhất (VD: PN001...)"],
            ["NgayNhap", "DATETIME", "NO", "", "Thời điểm nhập kho hàng từ nhà cung cấp"],
            ["MaNCC", "NVARCHAR(20)", "NO", "FK", "Khóa ngoại tham chiếu Nhà cung cấp (NCC)"],
            ["MaNV", "NVARCHAR(20)", "YES", "FK", "Khóa ngoại nhân viên thực hiện nhập kho (NV)"],
            ["TongTien", "DECIMAL(18,2)", "NO", "", "Tổng chi phí thanh toán cho lô hàng nhập"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableCthdSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(6, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaHD", "NVARCHAR(20)", "NO", "PK, FK", "Khóa ngoại tham chiếu bảng hóa đơn mẹ (HD)"],
            ["MaSach", "NVARCHAR(20)", "NO", "PK, FK", "Khóa ngoại tham chiếu đầu sách bán (Sach)"],
            ["SoLuong", "INT", "NO", "", "Số lượng bản sách mua trong đơn hàng"],
            ["DonGiaBan", "DECIMAL(18,2)", "NO", "", "Đơn giá bán thực tế tại thời điểm xuất hóa đơn"],
            ["ThanhTien", "DECIMAL(18,2)", "NO", "", "Thành tiền dòng = SoLuong * DonGiaBan"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableCtpnhSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(6, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaPNH", "NVARCHAR(20)", "NO", "PK, FK", "Khóa ngoại tham chiếu phiếu nhập hàng mẹ (PNH)"],
            ["MaSach", "NVARCHAR(20)", "NO", "PK, FK", "Khóa ngoại tham chiếu đầu sách nhập kho (Sach)"],
            ["SoLuongNhap", "INT", "NO", "", "Số lượng bản sách nhập về từ nhà cung cấp"],
            ["DonGiaNhap", "DECIMAL(18,2)", "NO", "", "Đơn giá nhập mua đầu vào của sách"],
            ["ThanhTien", "DECIMAL(18,2)", "NO", "", "Thành tiền dòng = SoLuongNhap * DonGiaNhap"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableKhSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(7, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaKH", "NVARCHAR(20)", "NO", "PK", "Mã khách hàng duy nhất (VD: KH001, KH002)"],
            ["HoTen", "NVARCHAR(150)", "NO", "", "Họ và tên khách hàng"],
            ["SoDienThoai", "NVARCHAR(20)", "NO", "UQ", "Số điện thoại liên lạc nhận hàng"],
            ["DiaChi", "NVARCHAR(255)", "YES", "", "Địa chỉ giao hàng mặc định"],
            ["DiemThuong", "INT", "NO", "", "Điểm tích lũy thành viên mua sắm"],
            ["TrangThai", "NVARCHAR(30)", "NO", "", "Trạng thái hoạt động (HoatDong / Khoa)"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableNvSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(9, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaNV", "NVARCHAR(20)", "NO", "PK", "Mã nhân viên (VD: NV001, NV002)"],
            ["HoTen", "NVARCHAR(150)", "NO", "", "Họ và tên nhân viên cửa hàng"],
            ["NgaySinh", "DATETIME", "YES", "", "Ngày sinh (kiểm tra đủ tuổi lao động qua ThamSo)"],
            ["GioiTinh", "NVARCHAR(10)", "YES", "", "Giới tính (Nam, Nữ, Khác)"],
            ["SoDienThoai", "NVARCHAR(20)", "YES", "UQ", "Số điện thoại di động"],
            ["Email", "NVARCHAR(150)", "YES", "UQ", "Hòm thư điện tử liên lạc"],
            ["LuongCB", "DECIMAL(18,2)", "NO", "", "Mức lương cơ bản hàng tháng"],
            ["IDTaiKhoan", "NVARCHAR(20)", "YES", "FK", "Khóa ngoại liên kết bảng tài khoản đăng nhập (TaiKhoan)"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableTaiKhoanSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(6, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["IDTaiKhoan", "NVARCHAR(20)", "NO", "PK", "Mã định danh tài khoản"],
            ["TenDangNhap", "NVARCHAR(50)", "NO", "UQ", "Tên tài khoản đăng nhập hệ thống"],
            ["MatKhauHash", "NVARCHAR(255)", "NO", "", "Mật khẩu đã được mã hóa băm PBKDF2 an toàn"],
            ["IDVaiTro", "NVARCHAR(20)", "NO", "FK", "Khóa ngoại tham chiếu nhóm quyền bảng VaiTro"],
            ["TrangThai", "NVARCHAR(30)", "NO", "", "Trạng thái (KichHoat / Khoa)"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableVaiTroSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(4, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["IDVaiTro", "NVARCHAR(20)", "NO", "PK", "Mã vai trò (ROLE_MANAGER, ROLE_STAFF, ROLE_WAREHOUSE)"],
            ["TenVaiTro", "NVARCHAR(100)", "NO", "", "Tên hiển thị vai trò (Quản trị viên, Nhân viên thu ngân...)"],
            ["MoTa", "NVARCHAR(255)", "YES", "", "Diễn giải phạm vi quyền hạn trong hệ thống"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableVoucherSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(8, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaVoucher", "NVARCHAR(30)", "NO", "PK", "Mã code voucher giảm giá (VD: GIAM20K, CHAOSONG2026)"],
            ["TenVoucher", "NVARCHAR(150)", "NO", "", "Tên chương trình ưu đãi"],
            ["PhanTramGiam", "DECIMAL(5,2)", "YES", "", "Tỷ lệ phần trăm chiết khấu đơn hàng"],
            ["GiamToiDa", "DECIMAL(18,2)", "YES", "", "Số tiền giảm tối đa trần cho phép"],
            ["DonHangToiThieu", "DECIMAL(18,2)", "NO", "", "Giá trị đơn hàng tối thiểu để được áp dụng"],
            ["NgayBatDau", "DATETIME", "NO", "", "Thời điểm bắt đầu có hiệu lực"],
            ["NgayKetThuc", "DATETIME", "NO", "", "Thời điểm kết thúc hết hiệu lực"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableLoaiSachSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(4, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaLoai", "NVARCHAR(20)", "NO", "PK", "Mã thể loại sách (VD: L01, L02, L03)"],
            ["TenLoai", "NVARCHAR(100)", "NO", "", "Tên phân loại (Công nghệ thông tin, Văn học, Kinh tế...)"],
            ["MoTa", "NVARCHAR(255)", "YES", "", "Ghi chú tóm tắt về thể loại"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableNxbSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(5, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaNXB", "NVARCHAR(20)", "NO", "PK", "Mã nhà xuất bản (VD: NXB01, NXB02)"],
            ["TenNXB", "NVARCHAR(150)", "NO", "", "Tên nhà xuất bản (NXB Kim Đồng, NXB Trẻ, NXB Giáo Dục...)"],
            ["DiaChi", "NVARCHAR(255)", "YES", "", "Trụ sở chính nhà xuất bản"],
            ["DienThoai", "NVARCHAR(20)", "YES", "", "Số điện thoại liên hệ"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableTacGiaSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(5, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["MaTacGia", "NVARCHAR(20)", "NO", "PK", "Mã tác giả viết sách (VD: TG001, TG002)"],
            ["TenTacGia", "NVARCHAR(150)", "NO", "", "Họ tên tác giả (Nguyễn Nhật Ánh, Tony Buổi Sáng...)"],
            ["TieuSu", "NVARCHAR(MAX)", "YES", "", "Tiểu sử vắn tắt của tác giả"],
            ["QuocTich", "NVARCHAR(50)", "YES", "", "Quốc tịch của tác giả"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

        AddParagraphSpacing(doc);
    }

    private static void AddTableThamSoSpec(XWPFDocument doc)
    {
        var table = doc.CreateTable(5, 5);
        table.Width = 5000;
        string[] headers = ["Tên cột", "Kiểu dữ liệu", "Null", "Khóa", "Mô tả"];
        for (int c = 0; c < 5; c++) SetCell(table, 0, c, headers[c], true, "E2E8F0");

        string[][] cols = [
            ["TenThamSo", "NVARCHAR(50)", "NO", "PK", "Tên mã tham số cấu hình (VD: TyLeVAT, GiamGiaToiDa)"],
            ["GiaTri", "NVARCHAR(255)", "NO", "", "Giá trị cấu hình đang áp dụng"],
            ["MoTa", "NVARCHAR(255)", "YES", "", "Diễn giải ý nghĩa tham số hệ thống"],
            ["NgayCapNhat", "DATETIME", "YES", "", "Thời điểm cập nhật thay đổi giá trị gần nhất"]
        ];

        for (int r = 0; r < cols.Length; r++)
            for (int c = 0; c < 5; c++)
                SetCell(table, r + 1, c, cols[r][c], c == 0, null);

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
            ["DAO (Data Access)", "Server/DAO/Repositories", "Truy vấn CSDL: BookDao, OrderDao, CustomerDao, EmployeeDao, AccountDao, ParameterDao, ReportDao, InventoryDao."],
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
        var r = p.CreateRun();
        r.FontFamily = FontName;
        r.FontSize = 11;
        r.IsBold = bold;
        r.SetColor("0F172A");
        r.SetText(text);
    }

    private static void AddParagraphSpacing(XWPFDocument doc)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 0;
        p.SpacingAfter = 60;
    }
}
