namespace TrangSach.Shared.DTO
{
    public class CustomerQuarterSalesDto
    {
        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Quarter { get; set; }
        public int Orders { get; set; }
        public decimal Revenue { get; set; }

        public CustomerQuarterSalesDto() { }

        public CustomerQuarterSalesDto(string customerId, string customerName, int year, int quarter, int orders, decimal revenue)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            Year = year;
            Quarter = quarter;
            Orders = orders;
            Revenue = revenue;
        }
    }
}
