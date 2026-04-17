using Application.Common.DTOs;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class CustomerNotificationClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomerNotificationClient(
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

        public async Task<List<NotificationDto>> GetByUserAsync(int userId)
        {
            AddJwt();

            return await _http.GetFromJsonAsync<List<NotificationDto>>(
                $"api/notifications/user/{userId}")
                ?? new List<NotificationDto>();
        }

        public async Task MarkAsReadAsync(int id)
        {
            AddJwt();
            await _http.PutAsync($"api/notifications/read/{id}", null);
        }

        public async Task DeleteAsync(int id)
        {
            AddJwt();
            await _http.DeleteAsync($"api/notifications/{id}");
        }
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            AddJwt();

            return await _http.GetFromJsonAsync<int>(
                $"api/notifications/unread-count/{userId}");
        }
    }
}