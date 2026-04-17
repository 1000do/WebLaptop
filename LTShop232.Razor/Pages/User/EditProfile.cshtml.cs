using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Pages.User
{
    public class EditProfileModel : PageModel
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public EditProfileModel(IHttpClientFactory httpFactory, IConfiguration config)
        {
            _httpFactory = httpFactory;
            _config = config;
        }

        [BindProperty]
        public UpdateProfileVm Form { get; set; } = new();

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            var userId = HttpContext.Session.GetInt32("UserId")?.ToString();

            if (token == null || userId == null)
                return RedirectToPage("/User/Login");

            var client = _httpFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var api = _config["ApiSettings:BaseUrl"];

            var res = await client.GetAsync($"{api}api/user/{userId}");

            if (!res.IsSuccessStatusCode)
                return RedirectToPage("/User/Profile");

            var data = await res.Content.ReadFromJsonAsync<UserProfileVm>();

            Form = new UpdateProfileVm
            {
                UserId = int.Parse(userId),
                Name = data!.Name,
                Email = data.Email,
                PhoneNumber = data.PhoneNumber,
                Avatar = data.Avatar
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            var token = HttpContext.Session.GetString("JwtToken");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (token == null || userId == null)
                return RedirectToPage("/User/Login");

            var client = _httpFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var api = _config["ApiSettings:BaseUrl"];

            // 🚀 Upload avatar nếu có chọn file
            if (AvatarFile != null && AvatarFile.Length > 0)
            {
                using var content = new MultipartFormDataContent();
                using var stream = AvatarFile.OpenReadStream();

                content.Add(new StreamContent(stream), "file", AvatarFile.FileName);

                var uploadRes = await client.PostAsync(
                    $"{api}api/user/upload-avatar/{userId}",
                    content);

                if (!uploadRes.IsSuccessStatusCode)
                    return Page();
            }

            // 🚀 Update thông tin khác (không đụng tới Avatar)
            var res = await client.PutAsJsonAsync(
                $"{api}api/user/update-profile",
                Form);

            if (!res.IsSuccessStatusCode)
                return Page();

            return RedirectToPage("/User/Profile");
        }
    }
}