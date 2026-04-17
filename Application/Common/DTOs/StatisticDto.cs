namespace Application.Common.DTOs
{
    public class StatisticDto
    {
        public int Month { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }
    public class TopProductDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
    }
    public class TopCustomerDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Avatar { get; set; }

        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
