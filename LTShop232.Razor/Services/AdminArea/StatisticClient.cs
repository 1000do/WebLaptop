using LTShop232.Razor.Services;

public class StatisticClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _contextAccessor;

    public StatisticClient(ApiClient api, IHttpContextAccessor accessor)
    {
        _http = api.Http;
        _contextAccessor = accessor;
    }

    private void AddJwt()
    {
        var token = _contextAccessor.HttpContext?
            .Session.GetString("JwtToken");

        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<StatisticVm>> GetRevenueAsync(int year)
    {
        AddJwt();

        return await _http.GetFromJsonAsync<List<StatisticVm>>
            ($"api/statistic/revenue/{year}") ?? new();
    }

    public async Task<List<TopProductVm>> GetTopProductAsync(int year)
    {
        AddJwt();

        return await _http.GetFromJsonAsync<List<TopProductVm>>
            ($"api/statistic/top-product?year={year}&top=5") ?? new();
    }

    public string GetExportUrl(int year)
    {
        return $"api/statistic/export/{year}";
    }
    public async Task<List<TopCustomerVm>> GetTopCustomerAsync(int year)
    {
        AddJwt();

        return await _http.GetFromJsonAsync<List<TopCustomerVm>>
            ($"api/statistic/top-customer?year={year}&top=5") ?? new();
    }
}