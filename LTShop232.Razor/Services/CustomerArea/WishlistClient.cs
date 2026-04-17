using System.Text.Json;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class WishlistClient
    {
        private readonly ApiClient _api;

        public WishlistClient(ApiClient api)
        {
            _api = api;
        }

        public async Task<List<ProductViewVm>> GetMyWishlistAsync()
        {
            var response = await _api.Http.GetAsync("api/wishlist");
            if (!response.IsSuccessStatusCode)
                return new List<ProductViewVm>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<ProductViewVm>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<ProductViewVm>();
        }

        public async Task AddAsync(int productId)
        {
            await _api.Http.PostAsync($"Wishlist/{productId}", null);
        }

        public async Task RemoveAsync(int productId)
        {
            await _api.Http.DeleteAsync($"Wishlist/{productId}");
        }
    }
}