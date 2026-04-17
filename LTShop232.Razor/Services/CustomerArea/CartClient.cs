using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers; // thư viện htttp context
namespace LTShop232.Razor.Services.CustomerArea
{
    public class CartClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _contextAccessor; // đọc session
        public CartClient(ApiClient api, IHttpContextAccessor contextAccessor )
        {
            _http = api.Http;
            _contextAccessor = contextAccessor;
        }

        // Hàm Helper gắn token vào header trước mỗi request
        private void AttachToken()
        {
            var token = _contextAccessor.HttpContext?.Session.GetString( "JwtToken" );
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer" ,token );
            }
        }
        public async Task<CartVm> GetMyCartAsync()
        {
            try
            {
                AttachToken();
                return await _http.GetFromJsonAsync<CartVm>("api/cart/my-cart") ?? new CartVm();
            }
            catch
            {
                return new CartVm();
            }
        }

        public async Task AddToCartAsync(int productId, int quantity = 1)
        {
            AttachToken();
            await _http.PostAsJsonAsync("api/cart/add", new { productId, quantity });
        }

        public async Task UpdateQuantityAsync(int productId, int quantity)
        {
            AttachToken();
            await _http.PutAsync($"api/cart/update?productId={productId}&quantity={quantity}", null);
        }

        public async Task RemoveItemAsync(int productId)
        {
            AttachToken();
            await _http.DeleteAsync($"api/cart/remove/{productId}");
        }

        public async Task ClearCartAsync()
        {
            AttachToken();
            await _http.DeleteAsync("api/cart/clear");
        }
    }
}
