// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\ProductDto.cs

using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class ProductViewDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Company { get; set; }

        public int Stock { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }

        public decimal SalePrice => Price * (1 - (Discount ?? 0) / 100m);

        // FK
        public int CategoryId { get; set; }
        public int? TypeId { get; set; }
        public int? CpuId { get; set; }
        public int? ColorId { get; set; }

        // Display
        public string? CategoryName { get; set; }
        public string? ProductTypeName { get; set; }
        public string? CpuName { get; set; }
        public string? ColorName { get; set; }

        public string? MainImage { get; set; }
        public List<string> Images { get; set; } = new();
    }

    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Company { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không hợp lệ")]
        public int Stock { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Giá không hợp lệ")]
        public decimal Price { get; set; }

        [Range(typeof(decimal), "0", "100")]
        public decimal? Discount { get; set; } = 0;

        public string? ImageUrl { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public int CategoryId { get; set; }
        public int? TypeId { get; set; }
        public int? CpuId { get; set; }
        public int? ColorId { get; set; }
        public List<IFormFile> NewImages { get; set; } = new();
        // 🔥 url ảnh được chọn làm main
        public string? MainImageKey { get; set; }
    }

    public class ProductUpdateDto : ProductCreateDto
    {
        public int ProductId { get; set; }

        // 🔥 URL ảnh được chọn làm ảnh chính
        public List<string> RemoveImages { get; set; } = new();

    }

  
}