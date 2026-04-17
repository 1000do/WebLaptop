using Application.Common.DTOs;

public class AdminNotificationClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AdminNotificationClient(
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

    public async Task<List<NotificationDto>> GetAllAsync()
    {
        AddJwt();
        return await _http.GetFromJsonAsync<List<NotificationDto>>("api/notifications");
    }

    public async Task CreateAsync(NotificationDto dto)
    {
        AddJwt();
        await _http.PostAsJsonAsync("api/notifications", dto);
    }

    public async Task DeleteAsync(int id)
    {
        AddJwt();
        await _http.DeleteAsync($"api/notifications/{id}");
    }
}