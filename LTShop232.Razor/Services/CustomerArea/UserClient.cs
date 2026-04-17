using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class UserClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _contextAccessor;

        public UserClient(ApiClient api, IHttpContextAccessor contextAccessor)
        {
            _http = api.Http;
            _contextAccessor = contextAccessor;
        }

        // =========================
        // LOGIN
        // =========================
        public async Task<LoginVm?> LoginAsync(string username, string password)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<LoginVm>();

            if (result != null)
            {
                var session = _contextAccessor.HttpContext!.Session;

                session.SetString("JwtToken", result.Token);
                session.SetString("UserName", result.Username);
                //session.SetString("UserId", result.UserId.ToString());
                session.SetInt32("UserId", result.UserId);
                session.SetString("RoleId", result.RoleId ?? "");

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", result.Token);
            }

            return result;
        }

        // =========================
        // LOAD FULL NAME
        // =========================
        public async Task<string?> GetFullNameAsync()
        {
            AttachTokenFromSession();

            var response = await _http.GetAsync("api/auth/me/fullname");

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response
                .Content.ReadFromJsonAsync<FullNameResponse>();

            return result?.FullName;
        }
        private void AttachTokenFromSession()
        {
            var token = _contextAccessor.HttpContext?.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public void Logout()
        {
            _contextAccessor.HttpContext?.Session.Clear();
        }

        // Response model nội bộ
        private class FullNameResponse
        {
            public int UserId { get; set; }
            public string FullName { get; set; } = "";
        }

        public async Task<bool> RegisterAsync(RegisterVm vm)
        {
            var response = await _http.PostAsJsonAsync("api/auth/register", vm);
            return response.IsSuccessStatusCode;
        }

        public void SetToken(string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}