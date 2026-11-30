# BẢNG KHOANH VÙNG PHẠM VI MÃ NGUỒN THEO CÁC GÓI CHẤM ĐIỂM (50% - 70% - 100%)

Tài liệu này xác định chi tiết và đầy đủ các file, thư mục mã nguồn và hàm chức năng trong dự án **Trang Sách** tương ứng với từng gói chấm điểm của Giáo viên:
- **Gói 50%:** Viết CRUD của 3 lớp (GUI – BUS – DAO)
- **Gói 70%:** Viết hàm thống kê đơn giản (Dashboard / Số liệu tổng hợp nhanh)
- **Gói 100%:** Viết hàm thống kê chi tiết, phức tạp (Báo cáo đa chiều theo kỳ/ngày, phân tích danh mục, khách hàng, nhân viên, xuất file Excel/CSV/PDF, Print Preview)

---

## TỔNG QUAN KIẾN TRÚC 3 LỚP (3-TIER) TRONG HỆ THỐNG

Dự án tuân thủ nghiêm ngặt mô hình 3 lớp phân tách độc lập:
1. **Lớp Giao diện (GUI):** Nhận tương tác người dùng, hiển thị dữ liệu qua DataGridView / Form controls / Razor Pages, gọi hàm của lớp BUS.
2. **Lớp Nghiệp vụ (BUS - Business Logic Layer):** Kiểm tra tính hợp lệ dữ liệu (validation), xử lý nghiệp vụ, tính toán logic và gọi lớp DAO.
3. **Lớp Truy cập Dữ liệu (DAO - Data Access Object):** Thực thi các câu lệnh SQL thuần (SELECT, INSERT, UPDATE, DELETE, GROUP BY, SUM, COUNT,...) qua ADO.NET (`Microsoft.Data.SqlClient`) với cơ sở dữ liệu SQL Server.

---

## 1. GÓI 50%: VIẾT CRUD CỦA 3 LỚP (GUI - BUS - DAO)

Gói 50% tập trung vào việc thực hiện trọn vẹn các thao tác **Thêm, Xóa, Sửa, Đọc (Create, Read, Update, Delete - CRUD)** qua cả 3 tầng ứng dụng. Dự án hỗ trợ CRUD cho nhiều thực thể cốt lõi, trong đó điển hình nhất là **Sách (Books)**, **Khách hàng (Customers)**, **Nhân viên (Employees)**, **Hóa đơn & Bán hàng (Orders)**, và **Khuyến mãi / Voucher (Promotions)**.

### 1.1. Thực thể mẫu 1: Quản lý Sách (Books CRUD)
- **Lớp GUI (Presentation Layer):**
  - [Apps/Management/GUI/Forms/BooksPageForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/BooksPageForm.GUI.cs): Giao diện danh sách sách, hiển thị lưới tối ưu (giữ 9 cột cốt lõi, ẩn 7 cột thừa để vừa vặn màn hình), master-detail tác giả, nút Thêm, Sửa, Ẩn/Hiện sách.
  - [Apps/Management/GUI/Forms/ManagementForm.Books.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/ManagementForm.Books.GUI.cs): Điều hướng sự kiện nút bấm trên giao diện WinForms, hiển thị hộp thoại nhập liệu và gọi xuống BUS.
  - *(Phần Web tương ứng):* [Apps/Management/Web/GUI/Pages/Admin/Books/](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/Web/GUI/Pages/Admin/Books) (`Index.cshtml`, `Create.cshtml`, `Edit.cshtml`).
- **Lớp BUS (Business Logic Layer):**
  - [Server/BUS/Services/AdminBookService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminBookService.BUS.cs):
    - `CreateBook(CreateManagerBookDto dto)`: Kiểm tra ràng buộc hợp lệ của mã sách, tên sách, đơn giá, sau đó gọi DAO thêm mới.
    - `UpdateBook(string id, BookManagementCommandDto dto)`: Kiểm tra tính tồn tại và cập nhật thông tin sách qua DAO.
    - `SetBookVisibility(string id, bool active)`: Ẩn hoặc kích hoạt hiển thị sách.
  - [Server/BUS/Services/BookCatalogService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/BookCatalogService.BUS.cs): Tìm kiếm, lọc và phân trang danh mục sách.
- **Lớp DAO (Data Access Object):**
  - [Server/DAO/Repositories/CatalogDao.DAO.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/DAO/Repositories/CatalogDao.DAO.cs):
    - `GetBooks(...)`: Thực thi SQL `SELECT ... FROM Sach` kết hợp `LEFT JOIN` với bảng Thể loại (`LoaiSach`), NXB (`NhaXuatBan`), Tác giả (`TacGiaSach`).
    - `InsertBook(...)`: Thực thi câu lệnh SQL `INSERT INTO Sach (...) VALUES (...)`.
    - `UpdateBook(...)`: Thực thi câu lệnh SQL `UPDATE Sach SET ... WHERE MaSach = @id`.
    - `SetBookActive(...)`: Thực thi câu lệnh SQL `UPDATE Sach SET TrangThai = @active WHERE MaSach = @id`.

---

### 1.2. Thực thể mẫu 2: Quản lý Khách hàng (Customers CRUD)
- **Lớp GUI:**
  - [Apps/Management/GUI/Forms/CustomersPageForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/CustomersPageForm.GUI.cs): Giao diện bảng danh sách khách hàng, tìm kiếm và nút thao tác CRUD.
  - [Apps/Management/GUI/Forms/ManagementForm.Records.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/ManagementForm.Records.GUI.cs): Mở dialog tạo mới, sửa thông tin (Họ tên, SĐT, Địa chỉ, Ngày sinh), xóa khách hàng.
- **Lớp BUS:**
  - [Server/BUS/Services/AdminRecordsService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminRecordsService.BUS.cs):
    - `GetCustomers()`: Lấy danh sách khách hàng.
    - `CreateCustomer(SaveCustomerDto dto)`: Kiểm tra hợp lệ số điện thoại, định dạng họ tên trước khi ghi nhận.
    - `UpdateCustomer(string id, SaveCustomerDto dto)`: Cập nhật thông tin khách hàng.
    - `DeleteCustomer(string id)`: Kiểm tra ràng buộc khóa ngoại (nếu khách hàng đã có đơn hàng thì không được xóa).
- **Lớp DAO:**
  - [Server/DAO/Repositories/UserDao.DAO.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/DAO/Repositories/UserDao.DAO.cs):
    - `GetCustomers()`: Thực thi SQL `SELECT ... FROM KH kh LEFT JOIN TaiKhoan tk ON kh.IDTaiKhoan = tk.IDTaiKhoan`.
    - `InsertCustomer(...)`: Thực thi SQL `INSERT INTO KH (MaKH, HoTen, NgaySinh, SoDienThoai, DiaChiGiaoHang, IDTaiKhoan) VALUES (...)`.
    - `UpdateCustomer(...)`: Thực thi SQL `UPDATE KH SET HoTen = @name, NgaySinh = @birth, SoDienThoai = @phone, DiaChiGiaoHang = @addr WHERE MaKH = @id`.
    - `DeleteCustomer(...)`: Thực thi SQL `DELETE FROM KH WHERE MaKH = @id`.

---

### 1.3. Thực thể mẫu 3: Quản lý Hóa đơn & Bán hàng (Orders & Invoices)
- **Lớp GUI:**
  - [Apps/Management/GUI/Forms/OrdersPageForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/OrdersPageForm.GUI.cs):
    - 5 nút nghiệp vụ chuẩn: `[Tải]`, `[Tạo hóa đơn]`, `[In hóa đơn]`, `[Đổi trạng thái]`, `[Hủy hóa đơn]`.
    - Đã loại bỏ nút `Sửa thông tin` để đảm bảo tính bất biến của chứng từ tài chính kế toán.
    - Bảng chi tiết dòng hàng phía dưới (`detailGrid`) được sắp xếp chuẩn 8 cột rõ ràng (Mã sách, Tên sách, SL, Giá gốc, Đơn giá, % Giảm, CTKM, Thành tiền).
  - [Apps/Management/GUI/Forms/ManagementForm.OrdersInventory.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/ManagementForm.OrdersInventory.GUI.cs):
    - **Ràng buộc in hóa đơn:** Chặn không cho in hóa đơn đã bị hủy (`Cancelled`).
    - **Ràng buộc hủy hóa đơn:** Chặn không cho hủy hóa đơn đã thanh toán (`Paid`) hoặc đã hoàn tất (`Completed`).
  - [Apps/Management/GUI/Forms/OrderInvoicePrintForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/OrderInvoicePrintForm.GUI.cs):
    - Căn lề chuẩn 2 cột box alignment, tự động đo chiều cao ghi chú khuyến mãi nhiều dòng (không bị đè chữ).
    - Hiển thị tình trạng thanh toán nghiệp vụ: `ĐÃ THANH TOÁN (Tiền mặt / Chuyển khoản)` hoặc `Thu tiền khi giao hàng (COD)`.
    - Tách đều 2 cột chữ ký "Người mua hàng" và "Người lập hóa đơn" sang hai bên với khoảng trống ký tên 105px thoáng đãng.
- **Lớp BUS:**
  - [Server/BUS/Services/AdminOrderService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminOrderService.BUS.cs): `Create`, `UpdateStatus`, `MarkBankTransferPaid`.
  - [Server/BUS/Services/CustomerCommerceService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/CustomerCommerceService.BUS.cs): Xử lý luồng đặt hàng Web và luồng **Mua ngay (Instant Checkout)** độc lập, không lưu giỏ hàng.
- **Lớp DAO:**
  - [Server/DAO/Repositories/OrderDao.DAO.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/DAO/Repositories/OrderDao.DAO.cs): Thao tác SQL với bảng `HD`, `CTHD`, hoàn trả tồn kho `RestoreStock` khi hủy đơn hợp lệ.

---

### 1.4. Thực thể mẫu 4: Quản lý Khuyến mãi & Voucher (Promotions & Vouchers CRUD)
- **Lớp GUI:**
  - [Apps/Management/GUI/Forms/PromotionsPageForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/PromotionsPageForm.GUI.cs): Quản lý danh sách chương trình khuyến mãi (CTKM) theo sách hoặc theo hóa đơn.
  - [Apps/Management/GUI/Forms/VouchersPageForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/VouchersPageForm.GUI.cs): Quản lý danh sách mã giảm giá Voucher, có hiển thị rõ cột **Chương trình khuyến mãi** tương ứng.
  - [Apps/Management/GUI/Forms/ManagementForm.Promotions.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/ManagementForm.Promotions.GUI.cs): Xử lý mở form tạo / sửa CTKM và Voucher (bắt buộc chọn CTKM khi tạo Voucher).
  - *(Phần Khách hàng):* [Apps/Customer/Web/Pages/Promotions/Index.cshtml](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Customer/Web/Pages/Promotions/Index.cshtml): Trang hiển thị các chương trình khuyến mãi đang áp dụng cho khách hàng trên Web.
- **Lớp BUS:**
  - [Server/BUS/Services/AdminPromotionService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminPromotionService.BUS.cs): Quản lý tạo/sửa quy tắc khuyến mãi và áp dụng thời hạn.
  - [Server/BUS/Services/AdminVoucherService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminVoucherService.BUS.cs): Bắt buộc gán mã voucher vào CTKM và thiết lập mức % giảm giá cụ thể.
- **Lớp DAO:**
  - [Server/DAO/Repositories/PromotionDao.DAO.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/DAO/Repositories/PromotionDao.DAO.cs): Thao tác SQL với các bảng `CTKM`, `DieuKienKM`, `Voucher`.

---

## 2. GÓI 70%: VIẾT HÀM THỐNG KÊ ĐƠN GIẢN (DASHBOARD & CHỈ SỐ NHANH)

Gói 70% tập trung vào việc tổng hợp số liệu nhanh, các hàm aggregation cơ bản (SUM, COUNT, GROUP BY đơn giản) để trả về các thẻ chỉ số KPI tổng quan (Dashboard overview) và danh sách đơn hàng gần đây.

### 2.1. Lớp GUI (Hiển thị thẻ chỉ số thống kê tổng quan):
- [Apps/Management/GUI/Forms/DashboardPageForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/DashboardPageForm.GUI.cs):
  - Vẽ và hiển thị các Card thống kê tổng quan:
    - **Doanh thu tháng này** (Doanh thu các đơn hàng hoàn tất trong tháng).
    - **Số đơn hàng hôm nay** (Tổng số đơn phát sinh trong ngày).
    - **Số đơn đang chờ xử lý** (Đơn hàng ở trạng thái `Pending` / `Submitted`).
    - **Tổng số sách đang kinh doanh** và **Sách sắp hết hàng** (Tồn kho $\le 5$).
    - **Tổng số khách hàng đăng ký**.
  - Bảng danh sách hiển thị các **Đơn hàng mới nhất** vừa phát sinh.
- *(Phần Web tương ứng):* [Apps/Management/Web/GUI/Pages/Admin/Index.cshtml](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/Web/GUI/Pages/Admin/Index.cshtml).

### 2.2. Lớp BUS (Tổng hợp số liệu Dashboard):
- [Server/BUS/Services/AdminDashboardService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminDashboardService.BUS.cs):
  - Hàm `GetSummary()`:
    - Xác định mốc thời gian đầu ngày và đầu tháng (`today`, `monthStart`).
    - Gọi DAO lấy `revenue`, `ordersToday`, `pendingOrders`, `activeBooks`, `lowStockBooks`, `customerCount` và `recentOrders`.
    - Đóng gói toàn bộ vào DTO `ManagerDashboardDto`.

### 2.3. Lớp DAO (Các câu lệnh SQL Aggregation đơn giản):
- [Server/DAO/Repositories/ReportDao.DAO.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/DAO/Repositories/ReportDao.DAO.cs):
  - `GetMonthRevenue(DateTime monthStart)`:
    ```sql
    SELECT ISNULL(SUM(TongTien), 0) FROM HD WHERE TrangThaiDonHang = 'Completed' AND NgayLapHD >= @d
    ```
  - `CountOrdersToday(DateTime todayUtc)`:
    ```sql
    SELECT COUNT(1) FROM HD WHERE NgayLapHD >= @d
    ```
  - `CountOrdersByStatus(string status)`:
    ```sql
    SELECT COUNT(1) FROM HD WHERE TrangThaiDonHang = @s
    ```
  - `CountActiveBooks()`:
    ```sql
    SELECT COUNT(1) FROM Sach WHERE TrangThai = 1
    ```
  - `CountLowStockBooks(int threshold)`:
    ```sql
    SELECT COUNT(1) FROM Sach WHERE TrangThai = 1 AND SLCo <= @t
    ```
  - `CountCustomers()`:
    ```sql
    SELECT COUNT(1) FROM KH
    ```
  - `GetRecentOrders(int take)`:
    ```sql
    SELECT TOP (@take) h.MaHD, h.NgayLapHD, h.TrangThaiDonHang, h.TongTien, ISNULL(kh.HoTen, N'Khách vãng lai')
    FROM HD h LEFT JOIN KH kh ON h.MaKH = kh.MaKH ORDER BY h.NgayLapHD DESC
    ```

---

## 3. GÓI 100%: VIẾT HÀM THỐNG KÊ CHI TIẾT, PHỨC TẠP (REPORTING & ANALYTICS)

Gói 100% bao gồm toàn bộ hệ thống báo cáo chuyên sâu, thống kê đa chiều theo thời gian tùy biến, phân tích tỷ trọng doanh thu/lợi nhuận, hiệu suất bán hàng của nhân viên, phân tích sản phẩm bán chạy, khách hàng tiêu biểu và xuất báo cáo ra các định dạng chuẩn (Excel, CSV, PDF, Print Preview).

### 3.1. Lớp GUI (Trung tâm Báo cáo Doanh thu & Thống kê Chuyên sâu):
- [Apps/Management/GUI/Forms/ReportDashboardForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/ReportDashboardForm.GUI.cs):
  - Form báo cáo tài chính đồ sộ chuẩn đề bài, bao gồm 4 phần thống kê chuyên sâu:
    - **Mục 5.a:** Thống kê tổng tiền HĐ từ ngày a đến ngày b (Doanh thu, Chi phí, Lợi nhuận gộp).
    - **Mục 5.b:** Thống kê tổng tiền HĐ theo Tháng / Quý / Năm / Các năm (Ma trận Thu - Chi - Lợi nhuận).
    - **Mục 5.c:** Ma trận thống kê doanh số theo Nhân viên qua các năm và theo Khách hàng qua các năm (Ma trận NV x Năm, KH x Năm).
    - **Mục 5.d:** Ma trận tổng tiền HĐ theo Sản phẩm & Quý trong năm.
  - Tích hợp duy nhất 1 nút **"Biểu đồ thống kê"** tập trung ở góc trên bên phải thanh công cụ.
  - Tích hợp các nút xuất báo cáo chuẩn: **Xuất Excel (.xlsx)**, **Xuất CSV (.csv)** với căn lề, border và định dạng tiền tệ chuyên nghiệp.
- [Apps/Management/GUI/Forms/FinanceChartsForm.GUI.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/GUI/Forms/FinanceChartsForm.GUI.cs):
  - **Biểu đồ GDI+ vẽ trực tiếp cho cả 4 mục 5.a, 5.b, 5.c, 5.d**:
    - **5.a:** Biểu đồ cột Thu - Chi - Lợi nhuận với trục mốc 0đ và dải âm/dương thông minh.
    - **5.b:** Biểu đồ kết hợp cột kép (Doanh thu & Chi phí) cùng đường xu hướng Lợi nhuận (Trend line), tự động nhận diện lợi nhuận âm/dương.
    - **5.c:** Biểu đồ xếp hạng dạng dọc (Top Nhân viên ở trên, nét đứt, Top Khách hàng VIP ở dưới) kèm AutoScroll mượt mà.
    - **5.d:** Biểu đồ Top sản phẩm tiêu thụ lớn nhất theo Quý và Năm.
  - **Tính năng In & Xuất PDF biểu đồ:**
    - Nút **`[🖨 In / Xuất PDF]`** mở cửa sổ **Print Preview (Xem trước)** toàn màn hình.
    - Khổ giấy ngang Landscape với lề hẹp `Margins(30, 30, 30, 30)` mở rộng tối đa diện tích vẽ biểu đồ sắc nét.
- *(Phần Web tương ứng):* [Apps/Management/Web/GUI/Pages/Admin/Reports/](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/Web/GUI/Pages/Admin/Reports) (`Index.cshtml` và `Export.cshtml`).

### 3.2. Lớp BUS (Xử lý Tính toán Nghiệp vụ Thống kê Đa chiều):
- [Server/BUS/Services/AdminReportsService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/BUS/Services/AdminReportsService.BUS.cs):
  - Hàm `Get(DateOnly fromDate, DateOnly toDate)`:
    - Tính toán số ngày trong kỳ (hỗ trợ tối đa 10 năm).
    - Quy đổi múi giờ sang UTC để truy vấn dữ liệu chính xác từ database.
    - Tính toán kỳ trước (`previousFromUtc`) để xác định tỷ lệ tăng trưởng doanh thu so với cùng kỳ.
    - Tính toán **Giá vốn ước tính (Cost of Goods Sold)** dựa trên giá nhập trung bình của các phiếu nhập hàng:
      `estimatedCost = orderLines.Sum(line => averageCosts.GetValueOrDefault(line.BookId) * line.Qty)`
    - Tính **Lợi nhuận gộp (Gross Profit)**: `Doanh thu - Giá vốn`.
    - Sử dụng LINQ (`GroupBy`, `Select`, `OrderByDescending`) để gom nhóm và tổng hợp:
      - Thống kê doanh thu theo từng ngày liên tục (kể cả những ngày không có đơn hàng vẫn hiển thị mốc 0đ).
      - Thống kê Top sách bán chạy nhất (`BestSellerDto`).
      - Phân tích cơ cấu doanh số theo Thể loại (`CategorySalesDto`).
      - Xếp hạng đóng góp của khách hàng (`CustomerSalesDto`).
      - Tổng hợp doanh thu theo từng Tháng, Quý, Năm (`MonthlyRevenueDto`, `QuarterlyRevenueDto`, `YearlyRevenueDto`).
      - Đánh giá giá trị tồn kho theo từng thể loại (`CategoryInventorySummaryDto`).
    - Đóng gói toàn bộ vào DTO toàn diện `ManagerReportDto`.
- **Dịch vụ Xuất File Báo cáo (Import / Export BUS):**
  - [Apps/Management/BUS/ImportExport/ExcelWorkbookService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/BUS/ImportExport/ExcelWorkbookService.BUS.cs): Dựng bảng tính Excel chuyên nghiệp nhiều Sheet với NPOI: Header SeaGreen, Data Text Left, Data Number `#,##0` Right, DoubleBottomBorder hàng tổng kết, tự động padding độ rộng cột +1200.
  - [Apps/Management/BUS/ImportExport/BookExcelFileService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/BUS/ImportExport/BookExcelFileService.BUS.cs): Đọc / ghi file Excel OpenXML chuẩn.
  - [Apps/Management/BUS/ImportExport/BookCsvFileService.BUS.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Apps/Management/BUS/ImportExport/BookCsvFileService.BUS.cs): Xuất báo cáo sang CSV phân tách rõ ràng theo từng mục tương ứng với Excel.

### 3.3. Lớp DAO (Truy vấn Phức tạp với JOIN nhiều bảng và tính toán Aggregation):
- [Server/DAO/Repositories/ReportDao.DAO.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Server/DAO/Repositories/ReportDao.DAO.cs):
  - `GetAllOrdersInPeriod(DateTime fromUtc, DateTime untilUtc)`: Truy vấn toàn bộ đơn hàng trong kỳ và tính tổng số lượng món sách bằng Subquery:
    ```sql
    SELECT h.MaHD, h.NgayLapHD, h.TrangThaiDonHang, h.TongTien,
           ISNULL((SELECT SUM(SL) FROM CTHD c WHERE c.MaHD = h.MaHD), 0)
    FROM HD h
    WHERE h.NgayLapHD >= @from AND h.NgayLapHD < @until
    ```
  - `GetCompletedOrdersInPeriod(DateTime fromUtc, DateTime untilUtc)`: Kết hợp bảng `HD` với `KH` (Khách hàng) và `NV` (Nhân viên bán hàng) để lấy chi tiết đơn hàng đã hoàn tất:
    ```sql
    SELECT h.MaHD, h.NgayLapHD, ISNULL(h.MaKH,''), ISNULL(kh.HoTen, N'Khách vãng lai'),
           h.MaNV, ISNULL(nv.HoLot + ' ' + nv.Ten, N''), h.TongTien, h.TongGiamGia
    FROM HD h
    LEFT JOIN KH kh ON h.MaKH = kh.MaKH
    LEFT JOIN NV nv ON h.MaNV = nv.MaNV
    WHERE h.TrangThaiDonHang = 'Completed' AND h.NgayLapHD >= @from AND h.NgayLapHD < @until
    ```
  - `GetOrderLinesForPeriod(DateTime fromUtc, DateTime untilUtc)`: Thực hiện **JOIN 4 bảng** (`CTHD`, `HD`, `Sach`, `LoaiSach`) để bóc tách từng chi tiết dòng hàng của các hóa đơn thành công:
    ```sql
    SELECT c.MaHD, c.MaSach, ISNULL(s.TenSach, c.MaSach),
           ISNULL(ls.TenLoai, N'Chưa phân loại'), c.SL, c.DG, c.ThanhTien
    FROM CTHD c
    JOIN HD h ON c.MaHD = h.MaHD
    LEFT JOIN Sach s ON c.MaSach = s.MaSach
    LEFT JOIN LoaiSach ls ON s.MaLoai = ls.MaLoai
    WHERE h.TrangThaiDonHang = 'Completed' AND h.NgayLapHD >= @from AND h.NgayLapHD < @until
    ```
  - `GetAveragePurchaseCosts()`: Tính giá nhập bình quân của từng cuốn sách từ các phiếu nhập hàng hoàn tất:
    ```sql
    SELECT c.MaSach, AVG(c.DG)
    FROM CTPNH c
    JOIN PNH p ON c.MaPNH = p.MaPNH
    WHERE p.TrangThai = 'Completed'
    GROUP BY c.MaSach
    ```
  - `GetPurchaseSpendInPeriod(DateTime fromUtc, DateTime untilUtc)`: Tổng chi phí nhập hàng trong kỳ từ các phiếu nhập:
    ```sql
    SELECT ISNULL(SUM(c.ThanhTien), 0)
    FROM CTPNH c
    JOIN PNH p ON c.MaPNH = p.MaPNH
    WHERE p.TrangThai = 'Completed' AND p.NgayLap >= @from AND p.NgayLap < @until
    ```
  - `GetActiveInventory()`: Lấy số lượng tồn và giá bán của toàn bộ sách đang kinh doanh.

---

## 4. DỰ ÁN KIỂM THỬ TỰ ĐỘNG TOÀN DIỆN (AUTOMATED TEST SUITE & STRESS-TEST)

Dự án độc lập được cấu hình để kiểm thử bao phủ 100% chức năng hệ thống:
- **Mã nguồn:** [Tests/TrangSach.ComprehensiveTests/Program.cs](file:///c:/Users/duong/Downloads/Quản%20lý%20của%20hàng%20sách%20(C%23)/Tests/TrangSach.ComprehensiveTests/Program.cs).
- **Phạm vi kiểm thử:** Quét tự động qua cả 8 phân hệ (Xác thực, Sách, Nhập kho, Khuyến mãi, Hóa đơn, Khách hàng/Nhân viên, Báo cáo 5.a-5.d, Dashboard/Logs).
- **Lệnh chạy kiểm thử (Hỗ trợ chạy 1 tiếng / 60 phút):**
  ```powershell
  dotnet run --project Tests\TrangSach.ComprehensiveTests\TrangSach.ComprehensiveTests.csproj -- 60
  ```

---

## 5. BẢNG TỔNG HỢP TRA CỨU NHANH THEO GÓI CHẤM

| Gói chấm | Mức độ yêu cầu | Lớp GUI | Lớp BUS | Lớp DAO |
|:---:|---|---|---|---|
| **50%** | **CRUD 3 lớp** | - `BooksPageForm.GUI.cs`<br>- `CustomersPageForm.GUI.cs`<br>- `AuthorsPageForm.GUI.cs`<br>- `PromotionsPageForm.GUI.cs`<br>- `VouchersPageForm.GUI.cs`<br>- `OrdersPageForm.GUI.cs`<br>- `OrderInvoicePrintForm.GUI.cs`<br>- `ManagementForm.Books.GUI.cs`<br>- `ManagementForm.Promotions.GUI.cs`<br>- `ManagementForm.OrdersInventory.GUI.cs`<br>- `ManagementForm.Records.GUI.cs` | - `AdminBookService.BUS.cs`<br>- `AdminOrderService.BUS.cs`<br>- `AdminRecordsService.BUS.cs`<br>- `AdminPromotionService.BUS.cs`<br>- `AdminVoucherService.BUS.cs`<br>- `CustomerCommerceService.BUS.cs`<br>- `BookCatalogService.BUS.cs` | - `CatalogDao.DAO.cs`<br>- `UserDao.DAO.cs`<br>- `OrderDao.DAO.cs`<br>- `PromotionDao.DAO.cs` |
| **70%** | **Thống kê đơn giản**<br>*(Dashboard & Thẻ chỉ số)* | - `DashboardPageForm.GUI.cs`<br>- `Admin/Index.cshtml` (Web) | - `AdminDashboardService.BUS.cs` | - `ReportDao.DAO.cs`<br>*(Các hàm: `GetMonthRevenue`, `CountOrdersToday`, `CountOrdersByStatus`, `CountActiveBooks`, `CountLowStockBooks`, `CountCustomers`, `GetRecentOrders`)* |
| **100%** | **Thống kê chi tiết, phức tạp**<br>*(Báo cáo đa chiều 5.a-5.d, Biểu đồ thống kê GDI+, Lợi nhuận, Xuất Excel/CSV căn lề đẹp, In PDF Preview)* | - `ReportDashboardForm.GUI.cs`<br>- `FinanceChartsForm.GUI.cs`<br>- `Admin/Reports/Index.cshtml` (Web) | - `AdminReportsService.BUS.cs`<br>- `ExcelWorkbookService.BUS.cs`<br>- `BookExcelFileService.BUS.cs`<br>- `BookCsvFileService.BUS.cs` | - `ReportDao.DAO.cs`<br>*(Các hàm: `GetOrderLinesForPeriod`, `GetCompletedOrdersInPeriod`, `GetAllOrdersInPeriod`, `GetAveragePurchaseCosts`, `GetPurchaseSpendInPeriod`, `GetActiveInventory`)* |
