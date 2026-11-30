namespace TrangSach.Shared.DTO
{
    public class EmployeeQuarterSalesDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Quarter { get; set; }
        public int Orders { get; set; }
        public decimal Revenue { get; set; }

        public EmployeeQuarterSalesDto() { }

        public EmployeeQuarterSalesDto(string employeeId, string employeeName, int year, int quarter, int orders, decimal revenue)
        {
            EmployeeId = employeeId;
            EmployeeName = employeeName;
            Year = year;
            Quarter = quarter;
            Orders = orders;
            Revenue = revenue;
        }
    }
}
