// Project code file locations (maintain this list at the top of each file):
// - LTShop232.Razor\Services\CustomerArea\HomepageClient.cs

using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class HomepageClient
    {
        private readonly HttpClient _http;

        public HomepageClient(ApiClient api)
        {
            _http = api.Http;
        }

        public async Task<HomepageVm> GetHomepageAsync(int page = 1, int pageSize = 12)
        {
            var res = await _http.GetAsync(
                $"api/homepage?page={page}&pageSize={pageSize}");

            if (!res.IsSuccessStatusCode)
            {
                // log
                return new HomepageVm();
            }

            return await res.Content.ReadFromJsonAsync<HomepageVm>()
                   ?? new HomepageVm();
        }
        public async Task<ProductDetailVm?> GetProductDetailAsync(int id)
        {
            var res = await _http.GetAsync($"api/homepage/product/{id}");
            if (!res.IsSuccessStatusCode) return null;

            return await res.Content.ReadFromJsonAsync<ProductDetailVm>();
        }
        // lấy sản phẩm theo danh mục gọi API 
        public async Task<ProductPageVm?> GetProductsByCategoryAsync(int categoryId, int page = 1, int pageSize = 12)
        {
            var res = await _http.GetAsync($"api/homepage/category/{categoryId}?page={page}&pageSize={pageSize}");

            if (!res.IsSuccessStatusCode) return null;

            return await res.Content.ReadFromJsonAsync<ProductPageVm>();
        }
        // Gọi API Search Page
        public async Task<ProductPageVm?> GetProductsBySearchAsync(string keyword, int page = 1, int pageSize = 12)
        {
            var encodedKeyword = Uri.EscapeDataString(keyword);
            var res = await _http.GetAsync($"api/homepage/search-page?keyword={encodedKeyword}&page={page}&pageSize={pageSize}");

            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<ProductPageVm>();
        }
    }
}
