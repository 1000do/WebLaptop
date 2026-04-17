// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\ProductTypeDto.cs

namespace Application.Common.DTOs
{
    public class ProductTypeDto
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string? TypeDescription { get; set; }
    }
}

