using Application.Common.DTOs;

namespace LTShop232.Razor.Services.AdminArea
{
    public class ColorClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _accessor;

        public ColorClient(HttpClient http, IHttpContextAccessor accessor)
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

        public async Task<List<ColorDto>> GetAllAsync()
        {
            AddJwt();
            return await _http.GetFromJsonAsync<List<ColorDto>>("api/color")
                   ?? new List<ColorDto>();
        }

        public async Task<ColorDto?> GetByIdAsync(int id)
        {
            AddJwt();
            return await _http.GetFromJsonAsync<ColorDto>($"api/color/{id}");
        }

        public async Task CreateAsync(ColorDto dto)
        {
            AddJwt();
            await _http.PostAsJsonAsync("api/color", dto);
        }

        public async Task UpdateAsync(ColorDto dto)
        {
            AddJwt();
            await _http.PutAsJsonAsync($"api/color/{dto.ColorId}", dto);
        }

        public async Task DeleteAsync(int id)
        {
            AddJwt();
            await _http.DeleteAsync($"api/color/{id}");
        }
    }
}
