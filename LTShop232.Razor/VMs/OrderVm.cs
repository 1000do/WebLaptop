namespace LTShop232.Razor.VMs
{
    public class OrderVm
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public string? ReceiverName { get; set; }

        public int TotalQuantity { get; set; }

        public decimal? TotalPrice { get; set; }

        public int Status { get; set; }

        public int StatusPayment { get; set; }

        public int StatusTransport { get; set; }

        public int OrderAddressId { get; set; }
        public string? Note { get; set; }
        public string? AddressId { get; set; }

        public DateTime CreateAt { get; set; }

        public List<OrderDetailVm>? OrderDetails { get; set; }
    }
}