// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\OrderDto.cs

namespace Application.Common.DTOs
{
    public class OrderDetailDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}