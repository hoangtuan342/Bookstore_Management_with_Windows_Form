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
            if (days < 1) days = 1;
            if (days > 3650) days = 3650;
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
            var empYear = CalculateEmployeeSalesByYear(orders);
            var empQuarter = CalculateEmployeeSalesByQuarter(orders);
            var custYear = CalculateCustomerSalesByYear(orders);
            var custQuarter = CalculateCustomerSalesByQuarter(orders);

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
            foreach (var order in orders)
            {
                total += order.Total;
            }
            return total;
        }
        #endregion

        #region 5.b - Thống kê Thu - Chi - Lợi nhuận theo Thời gian
        /// <summary>
        /// Tính thống kê Thu - Chi - Lợi nhuận theo từng Tháng trong khoảng thời gian.
        /// </summary>
        public List<MonthlyRevenueDto> CalculateMonthlyRevenue(
            List<OrderReportItemDto> orders,
            List<PurchaseReportItemDto> purchases,
            DateOnly fromDate,
            DateOnly toDate)
        {
            var result = new List<MonthlyRevenueDto>();
            int y = fromDate.Year;
            int m = fromDate.Month;

            while (y < toDate.Year || (y == toDate.Year && m <= toDate.Month))
            {
                decimal rev = 0m;
                int ordCount = 0;
                foreach (var order in orders)
                {
                    var dt = order.CreatedAt.ToLocalTime();
                    if (dt.Year == y && dt.Month == m)
                    {
                        rev += order.Total;
                        ordCount++;
                    }
                }

                decimal spend = 0m;
                foreach (var purchase in purchases)
                {
                    var dt = purchase.CreatedAt.ToLocalTime();
                    if (dt.Year == y && dt.Month == m)
                    {
                        spend += purchase.Total;
                    }
                }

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
            var result = new List<QuarterlyRevenueDto>();
            int curY = fromDate.Year;
            int curQ = (fromDate.Month - 1) / 3 + 1;
            int lastY = toDate.Year;
            int lastQ = (toDate.Month - 1) / 3 + 1;

            while (curY < lastY || (curY == lastY && curQ <= lastQ))
            {
                decimal rev = 0m;
                int ordCount = 0;
                foreach (var order in orders)
                {
                    var dt = order.CreatedAt.ToLocalTime();
                    int q = (dt.Month - 1) / 3 + 1;
                    if (dt.Year == curY && q == curQ)
                    {
                        rev += order.Total;
                        ordCount++;
                    }
                }

                decimal spend = 0m;
                foreach (var purchase in purchases)
                {
                    var dt = purchase.CreatedAt.ToLocalTime();
                    int q = (dt.Month - 1) / 3 + 1;
                    if (dt.Year == curY && q == curQ)
                    {
                        spend += purchase.Total;
                    }
                }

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
            var result = new List<YearlyRevenueDto>();

            for (int y = fromDate.Year; y <= toDate.Year; y++)
            {
                decimal rev = 0m;
                int ordCount = 0;
                foreach (var order in orders)
                {
                    if (order.CreatedAt.ToLocalTime().Year == y)
                    {
                        rev += order.Total;
                        ordCount++;
                    }
                }

                decimal spend = 0m;
                foreach (var purchase in purchases)
                {
                    if (purchase.CreatedAt.ToLocalTime().Year == y)
                    {
                        spend += purchase.Total;
                    }
                }

                result.Add(new YearlyRevenueDto(y, rev, ordCount, spend, rev - spend));
            }
            return result;
        }
        #endregion

        #region 5.c - Thống kê Doanh số Nhân sự và Khách hàng
        /// <summary>
        /// Nghiệp vụ 5.c: Tính doanh số hóa đơn theo từng Nhân viên qua các Năm.
        /// </summary>
        public List<EmployeeYearSalesDto> CalculateEmployeeSalesByYear(List<OrderReportItemDto> orders)
        {
            var yearList = new List<EmployeeYearSalesDto>();

            foreach (var o in orders)
            {
                if (string.IsNullOrEmpty(o.EmployeeId)) continue;
                int y = o.CreatedAt.ToLocalTime().Year;

                EmployeeYearSalesDto? row = null;
                foreach (var item in yearList)
                {
                    if (item.EmployeeId == o.EmployeeId && item.Year == y)
                    {
                        row = item;
                        break;
                    }
                }

                if (row != null)
                {
                    row.Orders++;
                    row.Revenue += o.Total;
                }
                else
                {
                    yearList.Add(new EmployeeYearSalesDto(o.EmployeeId, o.EmployeeName, y, 1, o.Total));
                }
            }

            yearList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : string.Compare(a.EmployeeName, b.EmployeeName, StringComparison.Ordinal));
            return yearList;
        }

        /// <summary>
        /// Nghiệp vụ 5.c: Tính doanh số hóa đơn theo từng Nhân viên theo Quý.
        /// </summary>
        public List<EmployeeQuarterSalesDto> CalculateEmployeeSalesByQuarter(List<OrderReportItemDto> orders)
        {
            var quarterList = new List<EmployeeQuarterSalesDto>();

            foreach (var o in orders)
            {
                if (string.IsNullOrEmpty(o.EmployeeId)) continue;
                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                EmployeeQuarterSalesDto? row = null;
                foreach (var item in quarterList)
                {
                    if (item.EmployeeId == o.EmployeeId && item.Year == y && item.Quarter == q)
                    {
                        row = item;
                        break;
                    }
                }

                if (row != null)
                {
                    row.Orders++;
                    row.Revenue += o.Total;
                }
                else
                {
                    quarterList.Add(new EmployeeQuarterSalesDto(o.EmployeeId, o.EmployeeName, y, q, 1, o.Total));
                }
            }

            quarterList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : string.Compare(a.EmployeeName, b.EmployeeName, StringComparison.Ordinal));
            return quarterList;
        }

        /// <summary>
        /// Nghiệp vụ 5.c: Tính doanh số hóa đơn theo từng Khách hàng qua các Năm.
        /// </summary>
        public List<CustomerYearSalesDto> CalculateCustomerSalesByYear(List<OrderReportItemDto> orders)
        {
            var yearList = new List<CustomerYearSalesDto>();

            foreach (var o in orders)
            {
                if (string.IsNullOrEmpty(o.CustomerId)) continue;
                int y = o.CreatedAt.ToLocalTime().Year;

                CustomerYearSalesDto? row = null;
                foreach (var item in yearList)
                {
                    if (item.CustomerId == o.CustomerId && item.Year == y)
                    {
                        row = item;
                        break;
                    }
                }

                if (row != null)
                {
                    row.Orders++;
                    row.Revenue += o.Total;
                }
                else
                {
                    yearList.Add(new CustomerYearSalesDto(o.CustomerId, o.CustomerName, y, 1, o.Total));
                }
            }

            yearList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : string.Compare(a.CustomerName, b.CustomerName, StringComparison.Ordinal));
            return yearList;
        }

        /// <summary>
        /// Nghiệp vụ 5.c: Tính doanh số hóa đơn theo từng Khách hàng theo Quý.
        /// </summary>
        public List<CustomerQuarterSalesDto> CalculateCustomerSalesByQuarter(List<OrderReportItemDto> orders)
        {
            var quarterList = new List<CustomerQuarterSalesDto>();

            foreach (var o in orders)
            {
                if (string.IsNullOrEmpty(o.CustomerId)) continue;
                var dt = o.CreatedAt.ToLocalTime();
                int y = dt.Year;
                int q = (dt.Month - 1) / 3 + 1;

                CustomerQuarterSalesDto? row = null;
                foreach (var item in quarterList)
                {
                    if (item.CustomerId == o.CustomerId && item.Year == y && item.Quarter == q)
                    {
                        row = item;
                        break;
                    }
                }

                if (row != null)
                {
                    row.Orders++;
                    row.Revenue += o.Total;
                }
                else
                {
                    quarterList.Add(new CustomerQuarterSalesDto(o.CustomerId, o.CustomerName, y, q, 1, o.Total));
                }
            }

            quarterList.Sort((a, b) => a.Year != b.Year ? a.Year.CompareTo(b.Year) : a.Quarter != b.Quarter ? a.Quarter.CompareTo(b.Quarter) : string.Compare(a.CustomerName, b.CustomerName, StringComparison.Ordinal));
            return quarterList;
        }
        #endregion

        #region 5.d - Thống kê Doanh số Sản phẩm theo Quý và Năm
        /// <summary>
        /// Nghiệp vụ 5.d: Tính doanh số hóa đơn theo từng Sản phẩm theo từng Quý và Năm.
        /// </summary>
        public List<ProductQuarterSalesDto> CalculateProductSalesByQuarter(
            List<OrderReportItemDto> orders,
            List<OrderLineReportItemDto> orderLines,
            DateTime defaultUtc)
        {
            var result = new List<ProductQuarterSalesDto>();

            foreach (var line in orderLines)
            {
                // Tìm ngày lập hóa đơn tương ứng
                DateTime orderDate = defaultUtc;
                foreach (var order in orders)
                {
                    if (order.OrderId == line.OrderId)
                    {
                        orderDate = order.CreatedAt;
                        break;
                    }
                }

                var localDt = orderDate.ToLocalTime();
                int y = localDt.Year;
                int q = (localDt.Month - 1) / 3 + 1;

                // Cộng dồn theo (Mã sách, Năm, Quý)
                ProductQuarterSalesDto? prodRow = null;
                foreach (var item in result)
                {
                    if (item.BookId == line.BookId && item.Year == y && item.Quarter == q)
                    {
                        prodRow = item;
                        break;
                    }
                }
                if (prodRow != null)
                {
                    prodRow.Quantity += line.Qty;
                    prodRow.Revenue += line.LineTotal;
                }
                else
                {
                    result.Add(new ProductQuarterSalesDto(line.BookId, line.BookTitle, y, q, line.Qty, line.LineTotal));
                }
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
