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

            // 1. Dữ liệu nguồn từ DAO
            var orders = _orderDao.GetCompletedOrdersInPeriod(fromUtc, untilUtc);
            var orderLines = _orderDao.GetOrderLinesForPeriod(fromUtc, untilUtc);
            var purchaseSpend = _inventoryDao.GetPurchaseSpendInPeriod(fromUtc, untilUtc);
            var purchases = _inventoryDao.GetCompletedPurchasesInPeriod(fromUtc, untilUtc);

            // 2. Nghiệp vụ 5.a: Tổng doanh thu
            var totalRevenue = CalculateTotalRevenue(orders);

            // 3. Nghiệp vụ 5.b: Thống kê Thu - Chi - Lợi nhuận theo Tháng / Quý / Năm
            var revByMonth = CalculateMonthlyRevenue(orders, purchases, fromDate, toDate);
            var revByQuarter = CalculateQuarterlyRevenue(orders, purchases, fromDate, toDate);
            var revByYear = CalculateYearlyRevenue(orders, purchases, fromDate, toDate);

            // 4. Nghiệp vụ 5.c: Thống kê doanh số theo Nhân viên và Khách hàng
            var (empYear, empQuarter) = CalculateEmployeeSales(orders);
            var (custYear, custQuarter) = CalculateCustomerSales(orders);

            // 5. Nghiệp vụ 5.d: Thống kê doanh số sản phẩm theo Quý và Năm
            var prodQuarter = CalculateProductSalesByQuarter(orders, orderLines, fromUtc);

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

        #region 5.a - Doanh thu tổng hợp
        /// <summary>
        /// Nghiệp vụ 5.a: Tính tổng doanh thu thực tế từ danh sách các hóa đơn bán hàng hoàn tất.
        /// </summary>
        public decimal CalculateTotalRevenue(List<OrderReportItemDto> orders)
        {
            decimal total = 0m;
            for (int i = 0; i < orders.Count; i++)
            {
                total += orders[i].Total;
            }
            return total;
        }
        #endregion

        #region 5.b - Ma trận Thu - Chi - Lợi nhuận theo Thời gian
        /// <summary>
        /// Tính thống kê Thu - Chi - Lợi nhuận theo từng Tháng trong khoảng thời gian.
        /// </summary>
        public List<MonthlyRevenueDto> CalculateMonthlyRevenue(
            List<OrderReportItemDto> orders, 
            List<PurchaseReportItemDto> purchases, 
            DateOnly fromDate, 
            DateOnly toDate)
        {
            var purchaseMap = new Dictionary<(int Year, int Month), decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                var dt = purchases[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, dt.Month);
                purchaseMap[key] = purchaseMap.GetValueOrDefault(key) + purchases[i].Total;
            }

            var salesMap = new Dictionary<(int Year, int Month), (decimal Revenue, int Orders)>();
            for (int i = 0; i < orders.Count; i++)
            {
                var dt = orders[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, dt.Month);
                var cur = salesMap.GetValueOrDefault(key);
                salesMap[key] = (cur.Revenue + orders[i].Total, cur.Orders + 1);
            }

            var result = new List<MonthlyRevenueDto>();
            int y = fromDate.Year;
            int m = fromDate.Month;
            while (y < toDate.Year || (y == toDate.Year && m <= toDate.Month))
            {
                var key = (y, m);
                decimal rev = salesMap.ContainsKey(key) ? salesMap[key].Revenue : 0m;
                int ordCount = salesMap.ContainsKey(key) ? salesMap[key].Orders : 0;
                decimal spend = purchaseMap.GetValueOrDefault(key);
                result.Add(new MonthlyRevenueDto(y, m, rev, ordCount, spend, rev - spend));

                m++;
                if (m > 12) { m = 1; y++; }
            }
            return result;
        }

        /// <summary>
        /// Tính thống kê Thu - Chi - Lợi nhuận theo từng Quý trong khoảng thời gian.
        /// </summary>
        public List<QuarterlyRevenueDto> CalculateQuarterlyRevenue(
            List<OrderReportItemDto> orders, 
            List<PurchaseReportItemDto> purchases, 
            DateOnly fromDate, 
            DateOnly toDate)
        {
            var purchaseMap = new Dictionary<(int Year, int Quarter), decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                var dt = purchases[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, (dt.Month - 1) / 3 + 1);
                purchaseMap[key] = purchaseMap.GetValueOrDefault(key) + purchases[i].Total;
            }

            var salesMap = new Dictionary<(int Year, int Quarter), (decimal Revenue, int Orders)>();
            for (int i = 0; i < orders.Count; i++)
            {
                var dt = orders[i].CreatedAt.ToLocalTime();
                var key = (dt.Year, (dt.Month - 1) / 3 + 1);
                var cur = salesMap.GetValueOrDefault(key);
                salesMap[key] = (cur.Revenue + orders[i].Total, cur.Orders + 1);
            }

            var result = new List<QuarterlyRevenueDto>();
            int curY = fromDate.Year;
            int curQ = (fromDate.Month - 1) / 3 + 1;
            int lastY = toDate.Year;
            int lastQ = (toDate.Month - 1) / 3 + 1;

            while (curY < lastY || (curY == lastY && curQ <= lastQ))
            {
                var key = (curY, curQ);
                decimal rev = salesMap.ContainsKey(key) ? salesMap[key].Revenue : 0m;
                int ordCount = salesMap.ContainsKey(key) ? salesMap[key].Orders : 0;
                decimal spend = purchaseMap.GetValueOrDefault(key);
                result.Add(new QuarterlyRevenueDto(curY, curQ, rev, ordCount, spend, rev - spend));

                curQ++;
                if (curQ > 4) { curQ = 1; curY++; }
            }
            return result;
        }

        /// <summary>
        /// Tính thống kê Thu - Chi - Lợi nhuận theo từng Năm trong khoảng thời gian.
        /// </summary>
        public List<YearlyRevenueDto> CalculateYearlyRevenue(
            List<OrderReportItemDto> orders, 
            List<PurchaseReportItemDto> purchases, 
            DateOnly fromDate, 
            DateOnly toDate)
        {
            var purchaseMap = new Dictionary<int, decimal>();
            for (int i = 0; i < purchases.Count; i++)
            {
                int y = purchases[i].CreatedAt.ToLocalTime().Year;
                purchaseMap[y] = purchaseMap.GetValueOrDefault(y) + purchases[i].Total;
            }

            var salesMap = new Dictionary<int, (decimal Revenue, int Orders)>();
            for (int i = 0; i < orders.Count; i++)
            {
                int y = orders[i].CreatedAt.ToLocalTime().Year;
                var cur = salesMap.GetValueOrDefault(y);
                salesMap[y] = (cur.Revenue + orders[i].Total, cur.Orders + 1);
            }

            var result = new List<YearlyRevenueDto>();
            for (int y = fromDate.Year; y <= toDate.Year; y++)
            {
                decimal rev = salesMap.ContainsKey(y) ? salesMap[y].Revenue : 0m;
                int ordCount = salesMap.ContainsKey(y) ? salesMap[y].Orders : 0;
                decimal spend = purchaseMap.GetValueOrDefault(y);
                result.Add(new YearlyRevenueDto(y, rev, ordCount, spend, rev - spend));
            }
            return result;
        }
        #endregion

        #region 5.c - Ma trận Doanh số Nhân sự và Khách hàng
        /// <summary>
        /// Nghiệp vụ 5.c: Tính doanh số hóa đơn theo từng Nhân viên (qua các Năm và các Quý).
        /// </summary>
        public (List<EmployeeYearSalesDto> YearSales, List<EmployeeQuarterSalesDto> QuarterSales) 
            CalculateEmployeeSales(List<OrderReportItemDto> orders)
        {
            var yearDict = new Dictionary<(string Id, string Name, int Year), (int Orders, decimal Total)>();
            var quarterDict = new Dictionary<(string Id, string Name, int Year, int Quarter), (int Orders, decimal Total)>();

            for (int i = 0; i < orders.Count; i++)
            {
                var o = orders[i];
                if (string.IsNullOrEmpty(o.EmployeeId)) continue;

                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                var yKey = (o.EmployeeId, o.EmployeeName, y);
                var yVal = yearDict.GetValueOrDefault(yKey);
                yearDict[yKey] = (yVal.Orders + 1, yVal.Total + o.Total);

                var qKey = (o.EmployeeId, o.EmployeeName, y, q);
                var qVal = quarterDict.GetValueOrDefault(qKey);
                quarterDict[qKey] = (qVal.Orders + 1, qVal.Total + o.Total);
            }

            var yearList = new List<EmployeeYearSalesDto>();
            foreach (var (k, v) in yearDict)
            {
                yearList.Add(new EmployeeYearSalesDto(k.Id, k.Name, k.Year, v.Orders, v.Total));
            }
            yearList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : string.Compare(a.EmployeeName, b.EmployeeName, StringComparison.Ordinal));

            var quarterList = new List<EmployeeQuarterSalesDto>();
            foreach (var (k, v) in quarterDict)
            {
                quarterList.Add(new EmployeeQuarterSalesDto(k.Id, k.Name, k.Year, k.Quarter, v.Orders, v.Total));
            }
            quarterList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : string.Compare(a.EmployeeName, b.EmployeeName, StringComparison.Ordinal));

            return (yearList, quarterList);
        }

        /// <summary>
        /// Nghiệp vụ 5.c: Tính doanh số hóa đơn theo từng Khách hàng (qua các Năm và các Quý).
        /// </summary>
        public (List<CustomerYearSalesDto> YearSales, List<CustomerQuarterSalesDto> QuarterSales) 
            CalculateCustomerSales(List<OrderReportItemDto> orders)
        {
            var yearDict = new Dictionary<(string Id, string Name, int Year), (int Orders, decimal Total)>();
            var quarterDict = new Dictionary<(string Id, string Name, int Year, int Quarter), (int Orders, decimal Total)>();

            for (int i = 0; i < orders.Count; i++)
            {
                var o = orders[i];
                if (string.IsNullOrEmpty(o.CustomerId)) continue;

                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                var yKey = (o.CustomerId, o.CustomerName, y);
                var yVal = yearDict.GetValueOrDefault(yKey);
                yearDict[yKey] = (yVal.Orders + 1, yVal.Total + o.Total);

                var qKey = (o.CustomerId, o.CustomerName, y, q);
                var qVal = quarterDict.GetValueOrDefault(qKey);
                quarterDict[qKey] = (qVal.Orders + 1, qVal.Total + o.Total);
            }

            var yearList = new List<CustomerYearSalesDto>();
            foreach (var (k, v) in yearDict)
            {
                yearList.Add(new CustomerYearSalesDto(k.Id, k.Name, k.Year, v.Orders, v.Total));
            }
            yearList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : string.Compare(a.CustomerName, b.CustomerName, StringComparison.Ordinal));

            var quarterList = new List<CustomerQuarterSalesDto>();
            foreach (var (k, v) in quarterDict)
            {
                quarterList.Add(new CustomerQuarterSalesDto(k.Id, k.Name, k.Year, k.Quarter, v.Orders, v.Total));
            }
            quarterList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : string.Compare(a.CustomerName, b.CustomerName, StringComparison.Ordinal));

            return (yearList, quarterList);
        }
        #endregion

        #region 5.d - Ma trận Doanh số Sản phẩm theo Quý và Năm
        /// <summary>
        /// Nghiệp vụ 5.d: Tính ma trận doanh số hóa đơn theo từng Sản phẩm theo từng Quý và Năm.
        /// </summary>
        public List<ProductQuarterSalesDto> CalculateProductSalesByQuarter(
            List<OrderReportItemDto> orders, 
            List<OrderLineReportItemDto> orderLines, 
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
                var dt = orderDateDict.TryGetValue(line.OrderId, out var orderDate) ? orderDate : defaultUtc;
                var localDt = dt.ToLocalTime();
                int y = localDt.Year;
                int q = (localDt.Month - 1) / 3 + 1;

                var key = (line.BookId, line.BookTitle, y, q);
                var cur = prodQuarterDict.GetValueOrDefault(key);
                prodQuarterDict[key] = (cur.Qty + line.Qty, cur.Total + line.LineTotal);
            }

            var result = new List<ProductQuarterSalesDto>();
            foreach (var (k, v) in prodQuarterDict)
            {
                result.Add(new ProductQuarterSalesDto(k.BookId, k.Title, k.Year, k.Quarter, v.Qty, v.Total));
            }
            result.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : b.Revenue.CompareTo(a.Revenue));

            return result;
        }
        #endregion

        private static DateTime ToUtc(DateOnly date)
        {
            var local = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(local, TimeZoneInfo.Local);
        }
    }
}
