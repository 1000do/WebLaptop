//Application/Services/HomepageService.cs
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class HomepageService : IHomepageService
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;

        public HomepageService(
            IProductRepository productRepo,
            ICategoryRepository categoryRepo,
            IMapper mapper)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }
        public async Task<HomepageDto> GetHomepageDataAsync(int page, int pageSize)
        {
            try
            {
                var result = new HomepageDto
                {
                    Page = page,
                    PageSize = pageSize
                };

                // Categories
                var categories = await _categoryRepo.GetAllCategoriesAsync().ToListAsync();

                var categoryDtos = _mapper.Map<List<MasterDataDto>>(categories);

                // ✅ Product base query
                var query = _productRepo.Query();

                result.TotalCount = await query.CountAsync();

                // ✅ Main products
                result.Products = _mapper.Map<List<ProductViewDto>>(
                    await query
                        .OrderByDescending(p => p.CreatedAt)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync()
                );

                // ✅ Flash sale
                result.FlashSaleProducts = _mapper.Map<List<ProductViewDto>>(
                    await query.Where(p => p.Discount > 5).Take(6).ToListAsync()
                );

                // ✅ Gaming
                result.GamingProducts = _mapper.Map<List<ProductViewDto>>(
                    await query.Where(p => p.TypeId == 1).Take(6).ToListAsync()
                );

                // ✅ Office
                result.OfficeProducts = _mapper.Map<List<ProductViewDto>>(
                    await query.Where(p => p.TypeId == 2).Take(6).ToListAsync()
                );

                // ✅ AI
                result.AiProducts = _mapper.Map<List<ProductViewDto>>(
                    await query.Where(p => p.TypeId == 3).Take(6).ToListAsync()
                );

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 HOMEPAGE ERROR");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }

        }

        // lấy sản phẩm theo Category
        public async Task<CategoryPageDto> GetProductsByCategoryAsync(int categoryId, int page, int pageSize)
        {
            // 1. Lấy thông tin Category để hiển thị tên
            var category = await _categoryRepo.GetCategoryByIdAsync(categoryId);
            if (category == null) return null;

            // 2. Query sản phẩm
            var query = _productRepo.Query()
                .Where(p => p.CategoryId == categoryId);

            var totalCount = await query.CountAsync();

            var products = await query
                .OrderByDescending(p => p.CreatedAt) // Mới nhất lên đầu
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 3. Map sang DTO
            return new CategoryPageDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.Name,
                Products = _mapper.Map<List<ProductViewDto>>(products),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        // Lấy dữ liệu chi tiết sản phẩm
        public async Task<ProductDetailDto> GetProductDetailAsync(int productId)
        {
            var product = await _productRepo.Query()
                .Include(p => p.Category)
                .Include(p => p.Cpu)
                .Include(p => p.Color)
                .Include(p => p.ProductType)
                .Include(p => p.ProductImages)
                .Include(p => p.Reviews).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null) return null;

            var related = await _productRepo.Query()
                .Where(p => p.CategoryId == product.CategoryId
                && p.ProductId != product.ProductId)
                .Include(p => p.ProductImages)
                .Take(6)
                .ToListAsync();

            var reviews = product.Reviews.OrderByDescending(r => r.UpdateAt ?? DateTime.MinValue).ToList();
            var totalReviews = reviews.Count;
            var averageStar = totalReviews > 0 ? reviews.Average(r => r.Star) : 0;
            var top3 = reviews.Take(3).ToList();

            return new ProductDetailDto
            {
                Product = _mapper.Map<ProductViewDto>(product),
                RelatedProducts = _mapper.Map<List<ProductViewDto>>(related),
                TotalReview = totalReviews,
                AverageStar = averageStar,
                TopReviews = _mapper.Map<List<ReviewDto>>(top3)


            };

        }

        public async Task<List<ProductViewDto>> SearchProductsAsync(string keyword, int limit = 5)
        {
            if (keyword == null) return new List<ProductViewDto>();

            keyword = keyword.ToLower();

            var query = _productRepo.Query()
                .Where(p => p.Name.ToLower().Contains(keyword))
                .OrderByDescending(p => p.ProductId)
                .Take(limit);

            var product = await query.ToListAsync();

            return _mapper.Map<List<ProductViewDto>>(product);

        }

        public async Task<CategoryPageDto> SearchProductsPaginatedAsync(string keyword, int page, int pageSize)
        {
            var query = _productRepo.Query();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(keyword));
            }

            var totalCount = await query.CountAsync();
            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Tái sử dụng lại CategoryPageDto để tiết kiệm công sức viết DTO/VM mới
            return new CategoryPageDto
            {
                CategoryId = 0, // Đánh dấu 0 là trang search
                CategoryName = $"Kết quả tìm kiếm cho: \"{keyword}\"",
                Products = _mapper.Map<List<ProductViewDto>>(products),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }

}
