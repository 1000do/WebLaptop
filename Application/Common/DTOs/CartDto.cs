// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\CartDto.cs
using System.ComponentModel.DataAnnotations;

namespace Application.Common.DTOs
{
    // DTO dùng để hiển thị giỏ hàng ra UI
    public class CartDto
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();

        // Tính tổng tiền ngay tại DTO để tiện hiển thị
        public decimal TotalPrice => Items.Sum(x => x.TotalPrice);
        public int TotalItems => Items.Sum(x => x.Quantity);
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }

    // DTO dùng để nhận dữ liệu từ Client khi thêm vào giỏ
    public class AddToCartDto
    {
        [Required]
        public int ProductId { get; set; }
        [Range(1, 100, ErrorMessage = "Số lượng phải ít nhất là 1")]
        public int Quantity { get; set; } = 1;
    }
}