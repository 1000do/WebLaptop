using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace LTShop232.Razor.Pages.User
{
    public class ProfileModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ProfileModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public UserProfileVm? User { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            var userId = HttpContext.Session.GetInt32("UserId")?.ToString();

            // ✅ DEBUG 1 — kiểm tra session
            Console.WriteLine("DEBUG Token = " + token);
            Console.WriteLine("DEBUG UserId = " + userId);

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userId))
            {
                Console.WriteLine("DEBUG -> thiếu session, redirect login");
                return RedirectToPage("/User/Login");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            // ✅ DEBUG 2 — kiểm tra base url
            Console.WriteLine("DEBUG BaseUrl = " + apiUrl);

            var fullUrl = $"{apiUrl}api/user/{userId}";

            // ✅ DEBUG 3 — kiểm tra URL thật sự gọi
            Console.WriteLine("DEBUG Calling URL = " + fullUrl);

            var response = await client.GetAsync(fullUrl);

            // ✅ DEBUG 4 — status code
            Console.WriteLine("DEBUG StatusCode = " + response.StatusCode);

            if (!response.IsSuccessStatusCode)
                return Page();

            var json = await response.Content.ReadAsStringAsync();

            Console.WriteLine("DEBUG JSON = " + json);

            User = JsonSerializer.Deserialize<UserProfileVm>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return Page();
        }
    }

    public class UserProfileVm
    {
        public string Username { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Avatar { get; set; }
    }
}