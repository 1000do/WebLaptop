// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\OrderDto.cs

namespace Application.Common.DTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }

        // 🧾 Thông tin người nhận
        public string ReceiverName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string AddressId { get; set; }
        public string Note { get; set; }

        // 💳 Thanh toán
        public string PaymentMethod { get; set; }
        public int StatusPayment { get; set; }

        // 🚚 Vận chuyển
        public int? StatusTransport { get; set; }

        // 📦 Đơn hàng
        public int TotalQuantity { get; set; }
        public decimal TotalPrice { get; set; }
        public int Status { get; set; }
        public DateTime? CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }

        // 🛒 Chi tiết sản phẩm trong đơn
        public string ProductImage { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; }

        public List<CartItemDto> Items { get; set; } = new();

    }
   
}
