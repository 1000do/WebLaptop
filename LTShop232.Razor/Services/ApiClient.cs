using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace LTShop232.Razor.Services;

public class ApiClient
{
    public HttpClient Http { get; }
    private readonly IHttpContextAccessor _accessor;

    public ApiClient(HttpClient http, IHttpContextAccessor accessor)
    {
        Http = http;
        _accessor = accessor;

        //var token = accessor.HttpContext?.Session.GetString("JwtToken");
        var token = accessor.HttpContext?.Request.Cookies["jwt_token"];

        if (!string.IsNullOrEmpty(token))
        {
            Http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
    private void AddJwtToHeader()
    {
        var token = _accessor.HttpContext?.Request.Cookies["jwt_token"];
        if (!string.IsNullOrEmpty(token))
        {
            if (Http.DefaultRequestHeaders.Authorization == null ||
                Http.DefaultRequestHeaders.Authorization.Parameter != token)
            {
                Http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
        else
        {
            Http.DefaultRequestHeaders.Authorization = null;
        }
    }

    // =============================
    // GET
    // =============================
    public async Task<T> GetAsync<T>(string url)
    {
        AddJwtToHeader();
        var response = await Http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>();
    }

    // =============================
    // POST
    // =============================
    public async Task PostAsync<T>(string url, T data)
    {
        AddJwtToHeader();
        var response = await Http.PostAsJsonAsync(url, data);
        response.EnsureSuccessStatusCode();
    }

    // =============================
    // PUT
    // =============================
    public async Task PutAsync<T>(string url, T data)
    {
        AddJwtToHeader();
        var response = await Http.PutAsJsonAsync(url, data);
        response.EnsureSuccessStatusCode();
    }

    // =============================
    // DELETE
    // =============================
    public async Task DeleteAsync(string url)
    {
        AddJwtToHeader();
        var response = await Http.DeleteAsync(url);
        response.EnsureSuccessStatusCode();
    }
}