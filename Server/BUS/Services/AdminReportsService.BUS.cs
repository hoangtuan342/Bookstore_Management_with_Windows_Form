using System;
using System.Collections.Generic;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    using OrderRecord = ValueTuple<string, DateTime, string, string, string, string, decimal, decimal>;
    using OrderLineRecord = ValueTuple<string, string, string, string, int, decimal, decimal>;
    using PurchaseRecord = ValueTuple<string, DateTime, decimal>;

    public class AdminReportsService
    {
        private readonly OrderDao _orderDao;
        private readonly InventoryDao _inventoryDao;

        public AdminReportsService() : this(new OrderDao(), new InventoryDao()) { }

        public AdminReportsService(OrderDao orderDao, InventoryDao inventoryDao)
        {
            _orderDao = orderDao;
            _inventoryDao = inventoryDao;
        }

        public AdminReportsService(BookStoreDao dao) : this(dao.Orders, dao.Inventory) { }

        public ManagerReportDto Get(int days = 30)
        {
            days = Math.Clamp(days, 1, 3650);
            var to = DateOnly.FromDateTime(DateTime.Now);
            return Get(to.AddDays(1 - days), to);
        }

        public ManagerReportDto Get(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
            {
                throw new ArgumentException("Ngày kết thúc phải bằng hoặc sau ngày bắt đầu.", nameof(toDate));
            }
            var days = toDate.DayNumber - fromDate.DayNumber + 1;
            if (days > 3650)
            {
                throw new ArgumentOutOfRangeException(nameof(toDate), "Khoảng thống kê tối đa là 10 năm.");
            }

            var fromUtc = ToUtc(fromDate);
            var untilUtc = ToUtc(toDate.AddDays(1));

            // 1. Dữ liệu nguồn từ DAO
            var orders = _orderDao.GetCompletedOrdersInPeriod(fromUtc, untilUtc);
            var orderLines = _orderDao.GetOrderLinesForPeriod(fromUtc, untilUtc);
            var purchaseSpend = _inventoryDao.GetPurchaseSpendInPeriod(fromUtc, untilUtc);
            var purchases = _inventoryDao.GetCompletedPurchasesInPeriod(fromUtc, untilUtc);

            // 2. Gọi các hàm nghiệp vụ chuyên biệt tính toán độc lập
            var totalRevenue = CalculateTotalRevenue(orders);
            var (revByMonth, revByQuarter, revByYear) = CalculateTimeMatrix(orders, purchases, fromDate, toDate);
            var (empYear, custYear, empQuarter, custQuarter) = CalculatePeopleSalesMatrix(orders);
            var prodQuarter = CalculateProductSalesMatrix(orders, orderLines, fromUtc);

            return new ManagerReportDto
            {
                Days = days,
                TotalOrders = orders.Count,
                Revenue = totalRevenue,
                PurchaseSpend = purchaseSpend,
                FromDate = fromDate.ToDateTime(TimeOnly.MinValue),
                ToDate = toDate.ToDateTime(TimeOnly.MinValue),
                RevenueByMonth = revByMonth,
                RevenueByQuarter = revByQuarter,
                RevenueByYear = revByYear,
                RevenueByEmployeeYear = empYear,
                RevenueByCustomerYear = custYear,
                RevenueByEmployeeQuarter = empQuarter,
                RevenueByCustomerQuarter = custQuarter,
                ProductSalesByQuarter = prodQuarter
            };
        }

        /// <summary>
        /// Nghiệp vụ 5.a: Tính tổng doanh thu thực tế từ danh sách các hóa đơn bán hàng hoàn tất.
        /// </summary>
        public decimal CalculateTotalRevenue(List<(string OrderId, DateTime CreatedAt, string CustomerId, string CustomerName, string? EmployeeId, string EmployeeName, decimal Total, decimal Discount)> orders)
        {
            decimal total = 0m;
            for (int i = 0; i < orders.Count; i++)
            {
                total += orders[i].Total;
            }
            return total;
        }

        /// <summary>
        /// Nghiệp vụ 5.b: Tính ma trận Thu - Chi - Lợi nhuận theo Tháng, Quý, Năm.
        /// </summary>
        public (List<MonthlyRevenueDto> ByMonth, List<QuarterlyRevenueDto> ByQuarter, List<YearlyRevenueDto> ByYear) 
            CalculateTimeMatrix(
                List<(string OrderId, DateTime CreatedAt, string CustomerId, string CustomerName, string? EmployeeId, string EmployeeName, decimal Total, decimal Discount)> orders, 
                List<(string Id, DateTime CreatedAt, decimal Total)> purchases, 
                DateOnly fromDate, 
                DateOnly toDate)
        {
            // 1. Phân bổ theo Tháng
            var monthlyPurchases = new Dictionary<(int Year, int Month), decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                var dt = purchases[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, dt.Month);
                if (!monthlyPurchases.ContainsKey(key)) monthlyPurchases[key] = 0m;
                monthlyPurchases[key] += purchases[i].Total;
            }

            var monthlySales = new Dictionary<(int Year, int Month), (decimal Revenue, int Orders)>();
            for (int i = 0; i < orders.Count; i++)
            {
                var dt = orders[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, dt.Month);
                if (!monthlySales.ContainsKey(key)) monthlySales[key] = (0m, 0);
                var current = monthlySales[key];
                monthlySales[key] = (current.Revenue + orders[i].Total, current.Orders + 1);
            }

            var revenueByMonth = new List<MonthlyRevenueDto>();
            int curY = fromDate.Year;
            int curM = fromDate.Month;
            while (curY < toDate.Year || (curY == toDate.Year && curM <= toDate.Month))
            {
                var key = (curY, curM);
                decimal rev = monthlySales.ContainsKey(key) ? monthlySales[key].Revenue : 0m;
                int ordCount = monthlySales.ContainsKey(key) ? monthlySales[key].Orders : 0;
                decimal spend = monthlyPurchases.ContainsKey(key) ? monthlyPurchases[key] : 0m;
                revenueByMonth.Add(new MonthlyRevenueDto(curY, curM, rev, ordCount, spend, rev - spend));

                curM++;
                if (curM > 12)
                {
                    curM = 1;
                    curY++;
                }
            }

            // 2. Phân bổ theo Quý
            var quarterlyPurchases = new Dictionary<(int Year, int Quarter), decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                var dt = purchases[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, (dt.Month - 1) / 3 + 1);
                if (!quarterlyPurchases.ContainsKey(key)) quarterlyPurchases[key] = 0m;
                quarterlyPurchases[key] += purchases[i].Total;
            }

            var quarterlySales = new Dictionary<(int Year, int Quarter), (decimal Revenue, int Orders)>();
            for (int i = 0; i < orders.Count; i++)
            {
                var dt = orders[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, (dt.Month - 1) / 3 + 1);
                if (!quarterlySales.ContainsKey(key)) quarterlySales[key] = (0m, 0);
                var current = quarterlySales[key];
                quarterlySales[key] = (current.Revenue + orders[i].Total, current.Orders + 1);
            }

            var revenueByQuarter = new List<QuarterlyRevenueDto>();
            curY = fromDate.Year;
            int curQ = (fromDate.Month - 1) / 3 + 1;
            int lastY = toDate.Year;
            int lastQ = (toDate.Month - 1) / 3 + 1;
            while (curY < lastY || (curY == lastY && curQ <= lastQ))
            {
                var key = (curY, curQ);
                decimal rev = quarterlySales.ContainsKey(key) ? quarterlySales[key].Revenue : 0m;
                int ordCount = quarterlySales.ContainsKey(key) ? quarterlySales[key].Orders : 0;
                decimal spend = quarterlyPurchases.ContainsKey(key) ? quarterlyPurchases[key] : 0m;
                revenueByQuarter.Add(new QuarterlyRevenueDto(curY, curQ, rev, ordCount, spend, rev - spend));

                curQ++;
                if (curQ > 4)
                {
                    curQ = 1;
                    curY++;
                }
            }

            // 3. Phân bổ theo Năm
            var yearlyPurchases = new Dictionary<int, decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                int y = purchases[i].CreatedAt.ToLocalTime().Year;
                if (!yearlyPurchases.ContainsKey(y)) yearlyPurchases[y] = 0m;
                yearlyPurchases[y] += purchases[i].Total;
            }

            var yearlySales = new Dictionary<int, (decimal Revenue, int Orders)>();
            for (int i = 0; i < orders.Count; i++)
            {
                int y = orders[i].CreatedAt.ToLocalTime().Year;
                if (!yearlySales.ContainsKey(y)) yearlySales[y] = (0m, 0);
                var current = yearlySales[y];
                yearlySales[y] = (current.Revenue + orders[i].Total, current.Orders + 1);
            }

            var revenueByYear = new List<YearlyRevenueDto>();
            for (int y = fromDate.Year; y <= toDate.Year; y++)
            {
                decimal rev = yearlySales.ContainsKey(y) ? yearlySales[y].Revenue : 0m;
                int ordCount = yearlySales.ContainsKey(y) ? yearlySales[y].Orders : 0;
                decimal spend = yearlyPurchases.ContainsKey(y) ? yearlyPurchases[y] : 0m;
                revenueByYear.Add(new YearlyRevenueDto(y, rev, ordCount, spend, rev - spend));
            }

            return (revenueByMonth, revenueByQuarter, revenueByYear);
        }

        /// <summary>
        /// Nghiệp vụ 5.c: Tính ma trận doanh số hóa đơn theo Nhân viên và Khách hàng (theo Năm và theo Quý).
        /// </summary>
        public (List<EmployeeYearSalesDto> EmpYear, List<CustomerYearSalesDto> CustYear, List<EmployeeQuarterSalesDto> EmpQuarter, List<CustomerQuarterSalesDto> CustQuarter)
            CalculatePeopleSalesMatrix(List<(string OrderId, DateTime CreatedAt, string CustomerId, string CustomerName, string? EmployeeId, string EmployeeName, decimal Total, decimal Discount)> orders)
        {
            // 1. Phân bổ Nhân viên
            var empYearDict = new Dictionary<(string Id, string Name, int Year), (int Orders, decimal Total)>();
            var empQuarterDict = new Dictionary<(string Id, string Name, int Year, int Quarter), (int Orders, decimal Total)>();

            for (int i = 0; i < orders.Count; i++)
            {
                var o = orders[i];
                var empId = o.EmployeeId;
                var empName = o.EmployeeName;
                var total = o.Total;
                if (string.IsNullOrEmpty(empId)) continue;

                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                var yKey = (empId, empName, y);
                if (!empYearDict.ContainsKey(yKey)) empYearDict[yKey] = (0, 0m);
                var yVal = empYearDict[yKey];
                empYearDict[yKey] = (yVal.Orders + 1, yVal.Total + total);

                var qKey = (empId, empName, y, q);
                if (!empQuarterDict.ContainsKey(qKey)) empQuarterDict[qKey] = (0, 0m);
                var qVal = empQuarterDict[qKey];
                empQuarterDict[qKey] = (qVal.Orders + 1, qVal.Total + total);
            }

            var revenueByEmployeeYear = new List<EmployeeYearSalesDto>();
            foreach (var kvp in empYearDict)
            {
                revenueByEmployeeYear.Add(new EmployeeYearSalesDto(kvp.Key.Id, kvp.Key.Name, kvp.Key.Year, kvp.Value.Orders, kvp.Value.Total));
            }
            revenueByEmployeeYear.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : string.Compare(a.EmployeeName, b.EmployeeName, StringComparison.Ordinal));

            var revenueByEmployeeQuarter = new List<EmployeeQuarterSalesDto>();
            foreach (var kvp in empQuarterDict)
            {
                revenueByEmployeeQuarter.Add(new EmployeeQuarterSalesDto(kvp.Key.Id, kvp.Key.Name, kvp.Key.Year, kvp.Key.Quarter, kvp.Value.Orders, kvp.Value.Total));
            }
            revenueByEmployeeQuarter.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : string.Compare(a.EmployeeName, b.EmployeeName, StringComparison.Ordinal));

            // 2. Phân bổ Khách hàng
            var custYearDict = new Dictionary<(string Id, string Name, int Year), (int Orders, decimal Total)>();
            var custQuarterDict = new Dictionary<(string Id, string Name, int Year, int Quarter), (int Orders, decimal Total)>();

            for (int i = 0; i < orders.Count; i++)
            {
                var o = orders[i];
                var custId = o.CustomerId;
                var custName = o.CustomerName;
                var total = o.Total;
                if (string.IsNullOrEmpty(custId)) continue;

                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                var yKey = (custId, custName, y);
                if (!custYearDict.ContainsKey(yKey)) custYearDict[yKey] = (0, 0m);
                var yVal = custYearDict[yKey];
                custYearDict[yKey] = (yVal.Orders + 1, yVal.Total + total);

                var qKey = (custId, custName, y, q);
                if (!custQuarterDict.ContainsKey(qKey)) custQuarterDict[qKey] = (0, 0m);
                var qVal = custQuarterDict[qKey];
                custQuarterDict[qKey] = (qVal.Orders + 1, qVal.Total + total);
            }

            var revenueByCustomerYear = new List<CustomerYearSalesDto>();
            foreach (var kvp in custYearDict)
            {
                revenueByCustomerYear.Add(new CustomerYearSalesDto(kvp.Key.Id, kvp.Key.Name, kvp.Key.Year, kvp.Value.Orders, kvp.Value.Total));
            }
            revenueByCustomerYear.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : string.Compare(a.CustomerName, b.CustomerName, StringComparison.Ordinal));

            var revenueByCustomerQuarter = new List<CustomerQuarterSalesDto>();
            foreach (var kvp in custQuarterDict)
            {
                revenueByCustomerQuarter.Add(new CustomerQuarterSalesDto(kvp.Key.Id, kvp.Key.Name, kvp.Key.Year, kvp.Key.Quarter, kvp.Value.Orders, kvp.Value.Total));
            }
            revenueByCustomerQuarter.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : string.Compare(a.CustomerName, b.CustomerName, StringComparison.Ordinal));

            return (revenueByEmployeeYear, revenueByCustomerYear, revenueByEmployeeQuarter, revenueByCustomerQuarter);
        }

        /// <summary>
        /// Nghiệp vụ 5.d: Tính ma trận doanh số hóa đơn theo Sản phẩm (theo Quý và theo Năm).
        /// </summary>
        public List<ProductQuarterSalesDto> CalculateProductSalesMatrix(
            List<(string OrderId, DateTime CreatedAt, string CustomerId, string CustomerName, string? EmployeeId, string EmployeeName, decimal Total, decimal Discount)> orders, 
            List<(string OrderId, string BookId, string BookTitle, string? CategoryName, int Qty, decimal UnitPrice, decimal LineTotal)> orderLines, 
            DateTime defaultUtc)
        {
            var orderDateDict = new Dictionary<string, DateTime>();
            for (int i = 0; i < orders.Count; i++)
            {
                orderDateDict[orders[i].OrderId] = orders[i].CreatedAt;
            }

            var prodQuarterDict = new Dictionary<(string BookId, string Title, int Year, int Quarter), (int Qty, decimal Total)>();
            for (int i = 0; i < orderLines.Count; i++)
            {
                var line = orderLines[i];
                var orderId = line.OrderId;
                var bookId = line.BookId;
                var bookTitle = line.BookTitle;
                var qty = line.Qty;
                var lineTotal = line.LineTotal;

                var dt = orderDateDict.ContainsKey(orderId) ? orderDateDict[orderId] : defaultUtc;
                var localDt = dt.ToLocalTime();
                int y = localDt.Year;
                int q = (localDt.Month - 1) / 3 + 1;

                var key = (bookId, bookTitle, y, q);
                if (!prodQuarterDict.ContainsKey(key)) prodQuarterDict[key] = (0, 0m);
                var cur = prodQuarterDict[key];
                prodQuarterDict[key] = (cur.Qty + qty, cur.Total + lineTotal);
            }

            var productSalesByQuarter = new List<ProductQuarterSalesDto>();
            foreach (var kvp in prodQuarterDict)
            {
                productSalesByQuarter.Add(new ProductQuarterSalesDto(kvp.Key.BookId, kvp.Key.Title, kvp.Key.Year, kvp.Key.Quarter, kvp.Value.Qty, kvp.Value.Total));
            }
            productSalesByQuarter.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : b.Revenue.CompareTo(a.Revenue));

            return productSalesByQuarter;
        }

        private static DateTime ToUtc(DateOnly date)
        {
            var local = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(local, TimeZoneInfo.Local);
        }
    }
}
