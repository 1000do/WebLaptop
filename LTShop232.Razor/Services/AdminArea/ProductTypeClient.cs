using Application.Common.DTOs;

namespace LTShop232.Razor.Services.AdminArea
{
    public class ProductTypeClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _accessor;

        public ProductTypeClient(HttpClient http, IHttpContextAccessor accessor)
        {
            _http = http;
            _accessor = accessor;
        }

        private void AddJwt()
        {
            var token = _accessor.HttpContext?.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<ProductTypeDto>> GetAllAsync()
        {
            AddJwt();
            return await _http.GetFromJsonAsync<List<ProductTypeDto>>("api/producttype")
                   ?? new List<ProductTypeDto>();
        }

        public async Task<ProductTypeDto?> GetByIdAsync(int id)
        {
            AddJwt();
            return await _http.GetFromJsonAsync<ProductTypeDto>($"api/producttype/{id}");
        }

        public async Task CreateAsync(ProductTypeDto dto)
        {
            AddJwt();
            await _http.PostAsJsonAsync("api/producttype", dto);
        }

        public async Task UpdateAsync(ProductTypeDto dto)
        {
            AddJwt();
            await _http.PutAsJsonAsync($"api/producttype/{dto.TypeId}", dto);
        }

        public async Task DeleteAsync(int id)
        {
            AddJwt();
            await _http.DeleteAsync($"api/producttype/{id}");
        }
    }
}
