using Application.Common.DTOs;

namespace LTShop232.Razor.Services.AdminArea
{
    public class CpuClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _accessor;

        public CpuClient(HttpClient http, IHttpContextAccessor accessor)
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

        public async Task<List<CpuDto>> GetAllAsync()
        {
            AddJwt();
            return await _http.GetFromJsonAsync<List<CpuDto>>("api/cpu")
                   ?? new List<CpuDto>();
        }

        public async Task<CpuDto?> GetByIdAsync(int id)
        {
            AddJwt();
            return await _http.GetFromJsonAsync<CpuDto>($"api/cpu/{id}");
        }

        public async Task CreateAsync(CpuDto dto)
        {
            AddJwt();
            await _http.PostAsJsonAsync("api/cpu", dto);
        }

        public async Task UpdateAsync(CpuDto dto)
        {
            AddJwt();
            await _http.PutAsJsonAsync($"api/cpu/{dto.CpuId}", dto);
        }

        public async Task DeleteAsync(int id)
        {
            AddJwt();
            await _http.DeleteAsync($"api/cpu/{id}");
        }
    }
}
