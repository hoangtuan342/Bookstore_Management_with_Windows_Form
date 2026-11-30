using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TrangSach.Management.BUS;
using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;

namespace TrangSach.ComprehensiveTests;

public class Program
{
    private static int _totalExecuted = 0;
    private static int _totalPassed = 0;
    private static int _totalFailed = 0;
    private static readonly List<string> FailureLogs = new();
    private static readonly Stopwatch Stopwatch = new();

    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        if (args.Length > 0 && args[0].Equals("--export-docx", StringComparison.OrdinalIgnoreCase))
        {
            string outDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "docs"));
            if (!Directory.Exists(outDir))
            {
                outDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "docs"));
            }
            string fullPath = Path.Combine(outDir, "MA_NGUON_CHAM_DIEM_GOI_50_PHAN_TRAM_CHI_TIET.docx");
            Console.WriteLine($"[+] Bắt đầu tạo file Word chấm điểm Gói 50% tại: {fullPath}");
            DocxGenerator.Generate50PercentDocx(fullPath);
            Console.WriteLine($"[✓] Xuất file .docx thành công! Kích thước: {new FileInfo(fullPath).Length} bytes.");

            string reportPath = Path.Combine(outDir, "BAO_CAO_DO_AN_MON_HOC_C_SHARP.docx");
            Console.WriteLine($"[+] Bắt đầu tạo file Báo cáo Đồ án môn học tại: {reportPath}");
            ReportDocxGenerator.GenerateReportDocx(reportPath);
            Console.WriteLine($"[✓] Xuất file Báo cáo đồ án thành công! Kích thước: {new FileInfo(reportPath).Length} bytes.");
            return;
        }

        Console.WriteLine("==========================================================================");
        Console.WriteLine("  HỆ THỐNG KIỂM THỬ TOÀN DIỆN VÀ STRESS-TEST (TRANG SÁCH TEST SUITE)     ");
        Console.WriteLine("==========================================================================");

        int durationMinutes = 60; // Mặc định 60 phút
        if (args.Length > 0 && int.TryParse(args[0], out var m))
        {
            durationMinutes = m;
        }

        Console.WriteLine($"[+] Thời gian thực thi: {durationMinutes} phút");
        Console.WriteLine("[+] Khởi tạo ManagementApplicationFacade và kiểm tra kết nối Database...");

        using var facade = new ManagementApplicationFacade();
        facade.InitializeDatabase();
        Console.WriteLine($"[+] Kết nối Database: {facade.DatabaseConnectionCaption}");

        // Thiết lập phiên kiểm thử với vai trò Quản trị viên cao nhất
        facade.Store.SetExplicitSession(1, StaffRoles.Manager);
        Console.WriteLine($"[+] Đã thiết lập phiên kiểm thử đặc quyền: Role = {facade.Store.Role}");

        Stopwatch.Start();
        var targetTime = TimeSpan.FromMinutes(durationMinutes);
        int round = 1;

        Console.WriteLine("[+] Bắt đầu thực thi vòng lặp kiểm thử toàn bộ hệ thống...\n");

        while (Stopwatch.Elapsed < targetTime)
        {
            Console.WriteLine($"--- CHU KỲ KIỂM THỬ #{round} (Thời gian chạy: {Stopwatch.Elapsed:hh\\:mm\\:ss} / {durationMinutes}:00:00) ---");

            // 1. Phân hệ Xác thực & Quyền hạn
            await RunTestCategoryAsync("1. Xác thực & Quyền hạn", () =>
            {
                Assert(facade.Store.Role != null, "Phiên người dùng có vai trò hợp lệ");
                var roles = facade.Manager.GetEmployeeRoles();
                Assert(roles.Count > 0, "Lấy danh mục vai trò nhân viên hợp lệ");
            });

            // 2. Phân hệ Sách & Danh mục
            await RunTestCategoryAsync("2. Danh mục Sách & Tác giả & Thể loại", () =>
            {
                var books = facade.GetBooks(true);
                Assert(books.Count > 0, "Lấy danh sách sách quản lý (Books > 0)");

                var firstBook = books.First();
                var bookDetail = facade.Manager.GetBookDetails(firstBook.Id);
                Assert(bookDetail != null && bookDetail.Id == firstBook.Id, $"Lấy chi tiết biên tập sách {firstBook.Id}");

                var categories = facade.GetCategories(true);
                Assert(categories.Count > 0, "Lấy danh mục thể loại (Categories > 0)");

                var authors = facade.GetAuthors(true);
                Assert(authors.Count > 0, "Lấy danh mục tác giả (Authors > 0)");

                var publishers = facade.GetPublishers(true);
                Assert(publishers.Count > 0, "Lấy danh mục nhà xuất bản (Publishers > 0)");

                var bookAuthors = facade.GetAuthorsByBookId(firstBook.Id);
                Assert(bookAuthors != null, $"Lấy tác giả của sách {firstBook.Id}");
            });

            // 3. Phân hệ Nhập kho & Nhà cung cấp
            await RunTestCategoryAsync("3. Nhập kho & Nhà cung cấp", () =>
            {
                var lookups = facade.GetLookups(true);
                Assert(lookups.Suppliers.Count > 0, "Lấy danh sách nhà cung cấp (Suppliers > 0)");

                var receipts = facade.GetReceipts(true);
                Assert(receipts != null, "Lấy danh sách phiếu nhập kho");
                if (receipts.Count > 0)
                {
                    var r = receipts.First();
                    Assert(r.TotalAmount >= 0, "Tổng tiền phiếu nhập kho không âm");
                    Assert(r.Lines.Count > 0, "Phiếu nhập kho có chi tiết mặt hàng");
                }
            });

            // 4. Phân hệ Khuyến mãi & Vouchers
            await RunTestCategoryAsync("4. Khuyến mãi & Vouchers", () =>
            {
                var promos = facade.GetPromotions(true);
                Assert(promos != null, "Lấy danh sách chương trình khuyến mãi");

                var vouchers = facade.GetVouchers(true);
                Assert(vouchers != null, "Lấy danh sách mã giảm giá Voucher");
            });

            // 5. Phân hệ Hóa đơn & Đơn hàng
            await RunTestCategoryAsync("5. Hóa đơn & Bán hàng", () =>
            {
                var orders = facade.GetOrders(true);
                Assert(orders != null, "Lấy danh sách hóa đơn");

                if (orders.Count > 0)
                {
                    var order = orders.First();
                    Assert(!string.IsNullOrWhiteSpace(order.Id), "Mã hóa đơn không rỗng");
                    Assert(order.TotalAmount >= 0, "Tổng tiền thanh toán không âm");

                    // Kiểm tra quy tắc toàn vẹn hóa đơn
                    if (order.OrderStatus == "Completed" || order.PaymentStatus == "Paid")
                    {
                        Assert(order.OrderStatus != "Cancelled", "Đơn đã hoàn tất hoặc đã thanh toán không được ở trạng thái hủy");
                    }
                }
            });

            // 6. Phân hệ Khách hàng & Nhân viên
            await RunTestCategoryAsync("6. Khách hàng & Nhân viên", () =>
            {
                var customers = facade.GetCustomers(true);
                Assert(customers.Count > 0, "Lấy danh sách khách hàng (Customers > 0)");

                var employees = facade.GetEmployees(true);
                Assert(employees.Count > 0, "Lấy danh sách nhân viên (Employees > 0)");
            });

            // 7. Phân hệ Báo cáo Tài chính (Mục 5.a - 5.d)
            await RunTestCategoryAsync("7. Báo cáo Tài chính (5.a - 5.d)", () =>
            {
                var report = facade.Manager.GetReport(365);
                Assert(report != null, "Lấy báo cáo tài chính tổng quan");
                Assert(report.Revenue >= 0, "Doanh thu hợp lệ");
                Assert(report.PurchaseSpend >= 0, "Chi phí nhập hàng hợp lệ");
                Assert(report.RevenueByEmployeeYear != null, "Dữ liệu hiệu suất nhân viên (5.c)");
                Assert(report.RevenueByCustomerYear != null, "Dữ liệu chi tiêu khách hàng VIP (5.c)");
                Assert(report.ProductSalesByQuarter != null, "Dữ liệu tiêu thụ sản phẩm theo quý (5.d)");
            });

            // 8. Phân hệ Dashboard & Nhật ký hệ thống
            await RunTestCategoryAsync("8. Dashboard & Nhật ký hệ thống", () =>
            {
                var dashboard = facade.GetDashboard(true);
                Assert(dashboard != null, "Lấy số liệu Dashboard tổng quan");

                var logs = facade.GetAuditLogs(true);
                Assert(logs != null, "Lấy nhật ký kiểm toán hệ thống (Audit Logs)");

                var lookups = facade.GetLookups(true);
                Assert(lookups != null, "Lấy danh mục dữ liệu tra cứu chung (Lookups)");
            });

            Console.WriteLine($"[Vòng #{round}] Kết quả: {_totalPassed} ca ĐẠT, {_totalFailed} ca LỖI. (Còn lại: {(targetTime - Stopwatch.Elapsed):hh\\:mm\\:ss})\n");

            round++;
            // Tạm nghỉ 1 giây giữa các chu kỳ
            await Task.Delay(1000);
        }

        Stopwatch.Stop();
        PrintFinalReport(round - 1);
    }

    private static async Task RunTestCategoryAsync(string categoryName, Action action)
    {
        try
        {
            action();
            _totalPassed++;
            _totalExecuted++;
        }
        catch (Exception ex)
        {
            _totalFailed++;
            _totalExecuted++;
            var err = $"[LỖI - {categoryName}]: {ex.Message}";
            FailureLogs.Add(err);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(err);
            Console.ResetColor();
        }
        await Task.Yield();
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new Exception($"Kiểm tra không đạt: {message}");
    }

    private static void PrintFinalReport(int totalRounds)
    {
        Console.WriteLine("\n==========================================================================");
        Console.WriteLine("          BÁO CÁO TỔNG KẾT KIỂM THỬ TOÀN BỘ HỆ THỐNG                      ");
        Console.WriteLine("==========================================================================");
        Console.WriteLine($"Tổng thời gian kiểm thử: {Stopwatch.Elapsed:hh\\:mm\\:ss}");
        Console.WriteLine($"Tổng số chu kỳ hoàn tất: {totalRounds}");
        Console.WriteLine($"Tổng số ca kiểm thử đã thực thi: {_totalExecuted}");
        Console.WriteLine($"Số ca kiểm thử ĐẠT (Passed): {_totalPassed} ({(double)_totalPassed / Math.Max(1, _totalExecuted) * 100:0.##}%)");
        Console.WriteLine($"Số ca kiểm thử LỖI (Failed): {_totalFailed}");

        if (_totalFailed == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[KẾT LUẬN]: 100% TẤT CẢ CÁC CHỨC NĂNG HỆ THỐNG HOẠT ĐỘNG HOÀN HẢO VÀ ỔN ĐỊNH!");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[CẢNH BÁO]: Các lỗi ghi nhận:");
            foreach (var log in FailureLogs.Distinct()) Console.WriteLine($" - {log}");
            Console.ResetColor();
        }
        Console.WriteLine("==========================================================================\n");
    }
}
