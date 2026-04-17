using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class HomepageDto
    {
        public List<ProductViewDto> Products { get; set; } = new();
        public List<CategoryDto> Categories { get; set; } = new();
        public List<ProductViewDto> FlashSaleProducts { get; set; } = new();
        public List<ProductViewDto> GamingProducts { get; set; } = new();
        public List<ProductViewDto> OfficeProducts { get; set; } = new();
        public List<ProductViewDto> AiProducts { get; set; } = new();

        // phân trang
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    // Dto chi tiết sản phẩm kèm sản phẩm liên quan
    public class ProductDetailDto
    {
        public ProductViewDto Product { get; set; } = null!;
        public List<ProductViewDto> RelatedProducts { get; set; } = new();

        public double AverageStar { get; set; }
        public int TotalReview { get; set; }
        public List<ReviewDto> TopReviews { get; set; } = new();
    }
    // Dto trang danh mục sản phẩm với phân trang
    public class CategoryPageDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public List<ProductViewDto> Products { get; set; } = new();

        // Phân trang
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
