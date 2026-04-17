using System.Text;
using System.Text.Json;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class AuthClient
    {
        private readonly HttpClient _http;

        public AuthClient(ApiClient api)
        {
            _http = api.Http;
        }

        public async Task<bool> SendOtp(string username)
        {
            var response = await _http.PostAsJsonAsync("api/auth/forgot-password", new
            {
                Username = username
            });

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ResetPassword(string username, string otp, string newPassword)
        {
            var response = await _http.PostAsJsonAsync("api/auth/reset-password", new
            {
                Username = username,
                Otp = otp,
                NewPassword = newPassword
            });

            return response.IsSuccessStatusCode;
        }
    }
}
