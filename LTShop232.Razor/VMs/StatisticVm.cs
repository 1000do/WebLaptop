namespace LTShop232.Razor.VMs
{
    public class StatisticVm
    {
        public int Month { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class TopProductVm
    {
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
    }
    public class TopCustomerVm
    {
        public string Name { get; set; } = string.Empty;
        public decimal TotalSpent { get; set; }
        public int OrderCount { get; set; }
    }
}