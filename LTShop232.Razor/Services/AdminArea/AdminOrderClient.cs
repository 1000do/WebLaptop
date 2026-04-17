using LTShop232.Razor.VMs;
using System.Net.Http.Headers;
using System.Text.Json;

namespace LTShop232.Razor.Services.AdminArea
{
    public class AdminOrderClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminOrderClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
        {
            _http = http;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddJwt()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<OrderVm>> GetAllAsync()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");

            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _http.GetAsync("api/Order/admin/all");

            var content = await response.Content.ReadAsStringAsync();

            Console.WriteLine("DEBUG JSON: " + content); // 🔥 in ra JSON

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API ERROR: {content}");
            }

            return JsonSerializer.Deserialize<List<OrderVm>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }

        public async Task<bool> UpdateStatusAsync(int orderId, int status)
        {
            AddJwt(); // 🔥 QUAN TRỌNG

            var response = await _http.PutAsJsonAsync($"api/Order/{orderId}/status", new
            {
                status = status
            });

            return response.IsSuccessStatusCode;
        }
    }
}