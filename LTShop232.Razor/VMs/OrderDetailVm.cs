namespace LTShop232.Razor.VMs
{
    public class OrderDetailVm
    {
        public int ProductId { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }

        public string? ProductName { get; set; }

        public string? ProductImage { get; set; }
    }
}