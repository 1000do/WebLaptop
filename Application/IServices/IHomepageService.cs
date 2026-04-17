using Application.Common.DTOs;

namespace Application.IServices
{
    public interface IHomepageService
    {
        Task<HomepageDto> GetHomepageDataAsync(int page, int pageSize);
        Task<ProductDetailDto> GetProductDetailAsync(int id);
        Task<CategoryPageDto> GetProductsByCategoryAsync(int categoryId, int page, int pageSize);

        Task<List<ProductViewDto>> SearchProductsAsync(string keyword, int limit = 5);
        Task<CategoryPageDto> SearchProductsPaginatedAsync(string keyword, int page, int pageSize);
    }
}
