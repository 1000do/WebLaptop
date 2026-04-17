// vị trí : LTShop232.Razor/VMs/HomepageVm.cs

namespace LTShop232.Razor.VMs
{


    public class HomepageVm
    {
        public List<ProductViewVm> Products { get; set; } = new();
        public List<CategoryVm> Categories { get; set; } = new();
        public List<ProductViewVm> FlashSaleProducts { get; set; } = new();
        public List<ProductViewVm> GamingProducts { get; set; } = new();
        public List<ProductViewVm> OfficeProducts { get; set; } = new();
        public List<ProductViewVm> AiProducts { get; set; } = new();

        // phân trang
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    // ViewModel cho trang danh mục với phân trang
    public class ProductPageVm
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public List<ProductViewVm> Products { get; set; } = new();

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        // Helper tính tổng số trang
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
    // DTO cho trang chi tiết sản phẩm
    public class ProductDetailVm
    {
        public ProductViewVm Product { get; set; } = null!;
        public List<ProductViewVm> RelatedProducts { get; set; } = new();
        // UI-only
        public bool IsInCart { get; set; }
        public bool IsInWishlist { get; set; }

        public double AverageStar { get; set; }
        public int TotalReview { get; set; }
        public List<ReviewVm> TopReviews { get; set; } = new();

        public string? MainImage { get; set; }
        public List<string> Images { get; set; } = new();

        public int CurrentUserId { get; set; }
    }
}
