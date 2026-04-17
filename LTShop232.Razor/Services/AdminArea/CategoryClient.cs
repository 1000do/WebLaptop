using Application.Common.DTOs;

namespace LTShop232.Razor.Services.AdminArea
{
    public class CategoryClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CategoryClient(
            HttpClient http,
            IHttpContextAccessor accessor)
        {
            _http = http;
            _httpContextAccessor = accessor;
        }

        private void AddJwt()
        {
            var token = _httpContextAccessor.HttpContext?
                .Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            AddJwt();
            return await _http.GetFromJsonAsync<List<CategoryDto>>("api/category")
                   ?? new List<CategoryDto>();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            AddJwt();
            return await _http.GetFromJsonAsync<CategoryDto>($"api/category/{id}");
        }

        public async Task CreateAsync(CategoryDto dto)
        {
            AddJwt();
            await _http.PostAsJsonAsync("api/category", dto);
        }

        public async Task UpdateAsync(CategoryDto dto)
        {
            AddJwt();
            await _http.PutAsJsonAsync($"api/category/{dto.Id}", dto);
        }

        public async Task DeleteAsync(int id)
        {
            AddJwt();
            await _http.DeleteAsync($"api/category/{id}");
        }
    }
}