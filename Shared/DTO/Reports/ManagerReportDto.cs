using System;
using System.Collections.Generic;

namespace TrangSach.Shared.DTO
{
    public class ManagerReportDto
    {
        public int Days { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal Revenue { get; set; }
        public decimal PurchaseSpend { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public List<MonthlyRevenueDto> RevenueByMonth { get; set; } = new List<MonthlyRevenueDto>();
        public List<QuarterlyRevenueDto> RevenueByQuarter { get; set; } = new List<QuarterlyRevenueDto>();
        public List<YearlyRevenueDto> RevenueByYear { get; set; } = new List<YearlyRevenueDto>();

        public List<EmployeeYearSalesDto> RevenueByEmployeeYear { get; set; } = new List<EmployeeYearSalesDto>();
        public List<CustomerYearSalesDto> RevenueByCustomerYear { get; set; } = new List<CustomerYearSalesDto>();
        public List<EmployeeQuarterSalesDto> RevenueByEmployeeQuarter { get; set; } = new List<EmployeeQuarterSalesDto>();
        public List<CustomerQuarterSalesDto> RevenueByCustomerQuarter { get; set; } = new List<CustomerQuarterSalesDto>();
        public List<ProductQuarterSalesDto> ProductSalesByQuarter { get; set; } = new List<ProductQuarterSalesDto>();

        public ManagerReportDto()
        {
        }
    }
}
