using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace LTShop232.Razor.Pages.User
{
    [IgnoreAntiforgeryToken]
    public class LoginModel : PageModel
    {
        private readonly UserClient _userClient;

        public LoginModel(UserClient userClient)
        {
            _userClient = userClient;
        }

        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Xóa cờ báo hiệu cũ để tránh chớp màn hình
            TempData.Remove("LoginSuccess");
            TempData.Remove("TempToken");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var result = await _userClient.LoginAsync(Username, Password);

            if (result == null)
            {
                ErrorMessage = "Sai tài khoản hoặc mật khẩu";
                return Page();
            }

            // ✅ Lưu JWT cookie để gọi API
            Response.Cookies.Append("jwt_token", result.Token, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                IsEssential = true
            });
            // Lấy name từ DB, fallback ra Username nếu null
            var displayName = result.Name ?? result.Username;

            // Lưu session
            HttpContext.Session.SetString("UserName", displayName);

            // CookieAuth claim cũng dùng displayName
            var claims = new List<Claim>
{
    new Claim(ClaimTypes.Name, displayName),     
    new Claim("FullName", displayName),         
    new Claim(ClaimTypes.NameIdentifier, result.UserId.ToString()),
    new Claim(ClaimTypes.Role, result.RoleId ?? "USER")
};
            HttpContext.Session.SetString("UserName", displayName); // giữ session

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true, // lưu lâu dài, survive browser restart
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                });

            // ✅ Xử lý redirect
            var redirectUrl = result.RoleId == "ADMIN" ? "/AdminArea/Dashboard/Index" : "/Index";
            return Redirect(redirectUrl);
        }

        public IActionResult OnPostLogout()
        {
            _userClient.Logout();
            TempData.Clear();
            HttpContext.Session.Clear();
            Response.Cookies.Delete("jwt_token");

            // Reset user
            HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());

            return RedirectToPage("/Index");
        }



        public async Task<IActionResult> OnPostGoogleLoginSession([FromForm] string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return BadRequest("Token null");

                Console.WriteLine("TOKEN SAVED: " + token);

                // 1️⃣ Parse JWT
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                var claims = jwtToken.Claims.ToList();

                foreach (var c in claims)
                {
                    Console.WriteLine($"{c.Type} = {c.Value}");
                }

                // 2️⃣ Lưu JWT cookie để middleware nhận
                Response.Cookies.Append("jwt_token", token, new CookieOptions
                {
                    HttpOnly = true,
                    Expires = DateTimeOffset.UtcNow.AddDays(7),
                    IsEssential = true
                });

                // 3️⃣ Lưu session
                var username = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
                var userId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                var roleId = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "USER";

                HttpContext.Session.SetString("JwtToken", token);
                _userClient.SetToken(token);

                var fullName = await _userClient.GetFullNameAsync();
                if (!string.IsNullOrEmpty(fullName))
                {
                    HttpContext.Session.SetString("UserName", fullName);

                    // overwrite claim Name = full name
                    claims.RemoveAll(c => c.Type == ClaimTypes.Name); // xóa claim cũ
                    claims.Add(new Claim(ClaimTypes.Name, fullName));
                }
                else if (!string.IsNullOrEmpty(username))
                {
                    HttpContext.Session.SetString("UserName", username);
                }

                if (int.TryParse(userId, out int uid))
                    HttpContext.Session.SetInt32("UserId", uid);

                HttpContext.Session.SetString("RoleId", roleId);

                // 4️⃣ Tạo CookieAuth để Razor Pages nhận diện login
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                    });

                // 5️⃣ Redirect sau khi đã có cookie + cookie auth
                return Redirect("/Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest(ex.Message);
            }
        }
    }
    public class TokenRequest
    {
        public string Token { get; set; } = "";
    }
}