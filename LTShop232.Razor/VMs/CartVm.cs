namespace LTShop232.Razor.VMs
{
    // ViewModel hiển thị giỏ hàng trên giao diện
    public class CartVm
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public List<CartItemVm> Items { get; set; } = new();

        // Chúng ta có thể để API tính toán trả về, hoặc tự tính ở Client. 
        // Ở đây tôi dùng property get/set để nhận giá trị từ JSON API gửi về (nếu có),
        // hoặc dùng logic tính toán lại để đảm bảo đồng bộ khi hiển thị.
        public decimal TotalPrice => Items.Sum(x => x.TotalPrice);
        public int TotalItems => Items.Sum(x => x.Quantity);
    }

    public class CartItemVm
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }
}
