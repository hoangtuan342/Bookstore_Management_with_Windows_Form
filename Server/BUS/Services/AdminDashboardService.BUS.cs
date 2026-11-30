using System;
using System.Linq;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminDashboardService
    {
        private readonly ReportDao _reportDao;

        public AdminDashboardService() : this(new ReportDao()) { }

        public AdminDashboardService(ReportDao reportDao)
        {
            _reportDao = reportDao;
        }

        public AdminDashboardService(BookStoreDao dao) : this(dao.Reports) { }

        public ManagerDashboardDto GetSummary()
        {
            var today = DateTime.UtcNow.Date;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var revenue = _reportDao.GetMonthRevenue(monthStart);
            var ordersToday = _reportDao.CountOrdersToday(today);
            var pendingOrders = _reportDao.CountOrdersByStatus("Pending");
            var activeBooks = _reportDao.CountActiveBooks();
            var lowStockBooks = _reportDao.CountLowStockBooks(5);
            var customerCount = _reportDao.CountCustomers();
            var recentOrders = _reportDao.GetRecentOrders(8);

            return new ManagerDashboardDto(
                revenue,
                ordersToday,
                pendingOrders,
                activeBooks,
                lowStockBooks,
                customerCount,
                recentOrders);
        }
    }
}
