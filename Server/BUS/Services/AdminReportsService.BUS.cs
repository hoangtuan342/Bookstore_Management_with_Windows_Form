using System;
using System.Collections.Generic;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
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
            var previousFromUtc = ToUtc(fromDate.AddDays(-days));

            // 1. Lấy dữ liệu nguồn từ DAO dưới dạng List
            var allOrders = _orderDao.GetAllOrdersInPeriod(fromUtc, untilUtc);
            var orders = _orderDao.GetCompletedOrdersInPeriod(fromUtc, untilUtc);
            var orderLines = _orderDao.GetOrderLinesForPeriod(fromUtc, untilUtc);
            var previousRevenue = _orderDao.GetPreviousPeriodRevenue(previousFromUtc, fromUtc);
            var previousCompletedCount = _orderDao.GetPreviousPeriodOrderCount(previousFromUtc, fromUtc);
            var purchaseSpend = _inventoryDao.GetPurchaseSpendInPeriod(fromUtc, untilUtc);
            var purchases = _inventoryDao.GetCompletedPurchasesInPeriod(fromUtc, untilUtc);

            // 2. Thống kê tổng hợp số lượng đơn hàng theo trạng thái (Mục 5.a)
            int processingCount = 0;
            int pendingCount = 0;
            int cancelledCount = 0;
            for (int i = 0; i < allOrders.Count; i++)
            {
                var status = allOrders[i].OrderStatus;
                if (status == "Confirmed" || status == "Shipping") processingCount++;
                else if (status == "Pending") pendingCount++;
                else if (status == "Cancelled") cancelledCount++;
            }

            decimal totalRevenue = 0m;
            decimal totalDiscount = 0m;
            for (int i = 0; i < orders.Count; i++)
            {
                totalRevenue += orders[i].Total;
                totalDiscount += orders[i].Discount;
            }
            decimal avgOrderValue = orders.Count == 0 ? 0m : totalRevenue / orders.Count;

            decimal? revChangePercent = previousRevenue == 0m ? null : decimal.Round((totalRevenue - previousRevenue) * 100m / previousRevenue, 1);
            decimal? ordChangePercent = previousCompletedCount == 0 ? null : decimal.Round((decimal)(orders.Count - previousCompletedCount) * 100m / previousCompletedCount, 1);

            // 3. Thống kê theo ngày (Dùng cho Biểu đồ xu hướng ngày)
            var purchasesByDay = new Dictionary<DateTime, decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                var dayKey = purchases[i].CreatedAt.ToLocalTime().Date;
                if (!purchasesByDay.ContainsKey(dayKey)) purchasesByDay[dayKey] = 0m;
                purchasesByDay[dayKey] += purchases[i].Total;
            }

            var ordersByDay = new Dictionary<DateTime, decimal>();
            var allOrdersCountByDay = new Dictionary<DateTime, int>();
            for (int i = 0; i < allOrders.Count; i++)
            {
                var dayKey = allOrders[i].CreatedAt.ToLocalTime().Date;
                if (!allOrdersCountByDay.ContainsKey(dayKey)) allOrdersCountByDay[dayKey] = 0;
                allOrdersCountByDay[dayKey]++;
            }
            for (int i = 0; i < orders.Count; i++)
            {
                var dayKey = orders[i].CreatedAt.ToLocalTime().Date;
                if (!ordersByDay.ContainsKey(dayKey)) ordersByDay[dayKey] = 0m;
                ordersByDay[dayKey] += orders[i].Total;
            }

            var revenueByDayList = new List<RevenueByDayDto>();
            for (int offset = 0; offset < days; offset++)
            {
                var currentDay = fromDate.AddDays(offset).ToDateTime(TimeOnly.MinValue);
                decimal dayRev = ordersByDay.ContainsKey(currentDay) ? ordersByDay[currentDay] : 0m;
                decimal daySpend = purchasesByDay.ContainsKey(currentDay) ? purchasesByDay[currentDay] : 0m;
                int dayOrderCount = allOrdersCountByDay.ContainsKey(currentDay) ? allOrdersCountByDay[currentDay] : 0;
                revenueByDayList.Add(new RevenueByDayDto(currentDay, dayRev, daySpend, dayOrderCount));
            }

            // 4. Thống kê 5.b: Theo Tháng, Quý, Năm (Thu - Chi - Lợi nhuận)
            // 4.1 Theo Tháng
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

            // 4.2 Theo Quý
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

            // 4.3 Theo Năm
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

            var yearList = new List<int>();
            for (int y = fromDate.Year; y <= toDate.Year; y++)
            {
                yearList.Add(y);
            }

            var revenueByYear = new List<YearlyRevenueDto>();
            for (int i = 0; i < yearList.Count; i++)
            {
                int y = yearList[i];
                decimal rev = yearlySales.ContainsKey(y) ? yearlySales[y].Revenue : 0m;
                int ordCount = yearlySales.ContainsKey(y) ? yearlySales[y].Orders : 0;
                decimal spend = yearlyPurchases.ContainsKey(y) ? yearlyPurchases[y] : 0m;
                revenueByYear.Add(new YearlyRevenueDto(y, rev, ordCount, spend, rev - spend));
            }

            // 5. Thống kê 5.c: Ma trận Nhân viên & Khách hàng
            // 5.c.1 Nhân viên theo Năm và Quý
            var empYearDict = new Dictionary<(string Id, string Name, int Year), (int Orders, decimal Total)>();
            var empQuarterDict = new Dictionary<(string Id, string Name, int Year, int Quarter), (int Orders, decimal Total)>();

            for (int i = 0; i < orders.Count; i++)
            {
                var o = orders[i];
                if (string.IsNullOrEmpty(o.EmployeeId)) continue;
                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                var yKey = (o.EmployeeId, o.EmployeeName, y);
                if (!empYearDict.ContainsKey(yKey)) empYearDict[yKey] = (0, 0m);
                var yVal = empYearDict[yKey];
                empYearDict[yKey] = (yVal.Orders + 1, yVal.Total + o.Total);

                var qKey = (o.EmployeeId, o.EmployeeName, y, q);
                if (!empQuarterDict.ContainsKey(qKey)) empQuarterDict[qKey] = (0, 0m);
                var qVal = empQuarterDict[qKey];
                empQuarterDict[qKey] = (qVal.Orders + 1, qVal.Total + o.Total);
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

            // 5.c.2 Khách hàng theo Năm và Quý
            var custYearDict = new Dictionary<(string Id, string Name, int Year), (int Orders, decimal Total)>();
            var custQuarterDict = new Dictionary<(string Id, string Name, int Year, int Quarter), (int Orders, decimal Total)>();

            for (int i = 0; i < orders.Count; i++)
            {
                var o = orders[i];
                if (string.IsNullOrEmpty(o.CustomerId)) continue;
                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                var yKey = (o.CustomerId, o.CustomerName, y);
                if (!custYearDict.ContainsKey(yKey)) custYearDict[yKey] = (0, 0m);
                var yVal = custYearDict[yKey];
                custYearDict[yKey] = (yVal.Orders + 1, yVal.Total + o.Total);

                var qKey = (o.CustomerId, o.CustomerName, y, q);
                if (!custQuarterDict.ContainsKey(qKey)) custQuarterDict[qKey] = (0, 0m);
                var qVal = custQuarterDict[qKey];
                custQuarterDict[qKey] = (qVal.Orders + 1, qVal.Total + o.Total);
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

            // 6. Thống kê 5.d: Sản phẩm theo Quý và Năm
            var orderDateDict = new Dictionary<string, DateTime>();
            for (int i = 0; i < orders.Count; i++)
            {
                orderDateDict[orders[i].OrderId] = orders[i].CreatedAt;
            }

            var prodQuarterDict = new Dictionary<(string BookId, string Title, int Year, int Quarter), (int Qty, decimal Total)>();
            for (int i = 0; i < orderLines.Count; i++)
            {
                var line = orderLines[i];
                var dt = orderDateDict.ContainsKey(line.OrderId) ? orderDateDict[line.OrderId] : fromUtc;
                var localDt = dt.ToLocalTime();
                int y = localDt.Year;
                int q = (localDt.Month - 1) / 3 + 1;

                var key = (line.BookId, line.BookTitle, y, q);
                if (!prodQuarterDict.ContainsKey(key)) prodQuarterDict[key] = (0, 0m);
                var cur = prodQuarterDict[key];
                prodQuarterDict[key] = (cur.Qty + line.Qty, cur.Total + line.LineTotal);
            }

            var productSalesByQuarter = new List<ProductQuarterSalesDto>();
            foreach (var kvp in prodQuarterDict)
            {
                productSalesByQuarter.Add(new ProductQuarterSalesDto(kvp.Key.BookId, kvp.Key.Title, kvp.Key.Year, kvp.Key.Quarter, kvp.Value.Qty, kvp.Value.Total));
            }
            productSalesByQuarter.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : b.Revenue.CompareTo(a.Revenue));

            var res = new ManagerReportDto
            {
                Days = days,
                TotalOrders = allOrders.Count,
                CompletedOrders = orders.Count,
                ProcessingOrders = processingCount,
                PendingOrders = pendingCount,
                CancelledOrders = cancelledCount,
                Revenue = totalRevenue,
                AverageOrderValue = avgOrderValue,
                Discounts = totalDiscount,
                PurchaseSpend = purchaseSpend,
                EstimatedCostOfGoods = purchaseSpend,
                EstimatedGrossProfit = totalRevenue - purchaseSpend,
                CostCoveragePercent = 100m,
                PreviousPeriodRevenue = previousRevenue,
                PreviousPeriodCompletedOrders = previousCompletedCount,
                RevenueChangePercent = revChangePercent,
                CompletedOrdersChangePercent = ordChangePercent,
                RevenueByDayDto = revenueByDayList,
                BestSellers = new List<BestSellerDto>(),
                RevenueByCategory = new List<CategorySalesDto>(),
                TopCustomers = new List<CustomerSalesDto>(),
                InventoryByCategory = new List<CategoryInventorySummaryDto>(),
                FromDate = fromDate.ToDateTime(TimeOnly.MinValue),
                ToDate = toDate.ToDateTime(TimeOnly.MinValue),
                RevenueByMonth = revenueByMonth,
                RevenueByQuarter = revenueByQuarter,
                RevenueByYear = revenueByYear,
                RevenueByEmployeeYear = revenueByEmployeeYear,
                RevenueByCustomerYear = revenueByCustomerYear,
                RevenueByEmployeeQuarter = revenueByEmployeeQuarter,
                RevenueByCustomerQuarter = revenueByCustomerQuarter,
                ProductSalesByQuarter = productSalesByQuarter
            };

            return res;
        }

        private static DateTime ToUtc(DateOnly date)
        {
            var local = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(local, TimeZoneInfo.Local);
        }
    }
}
