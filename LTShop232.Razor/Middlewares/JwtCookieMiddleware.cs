using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace LTShop232.Razor.Middlewares
{
    public class JwtCookieMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtCookieMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var token = context.Request.Cookies["jwt_token"];
            Console.WriteLine("=== JWT MIDDLEWARE START ===");

            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwt = handler.ReadJwtToken(token);

                    if (jwt.ValidTo < DateTime.UtcNow)
                    {
                        context.Response.Cookies.Delete("jwt_token"); // xóa nếu expired
                    }
                    else
                    {
                        // Build claims principal
                        var claims = jwt.Claims.ToList();
                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        // Sign in cookie auth
                        await context.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            principal,
                            new AuthenticationProperties
                            {
                                IsPersistent = true,
                                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                            });

                        context.User = principal;

                        // Restore session
                        var userId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                        var fullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value
               ?? claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
                        var role = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

                        if (int.TryParse(userId, out int uid))
                            context.Session.SetInt32("UserId", uid);

                        if (!string.IsNullOrEmpty(fullName))
                            context.Session.SetString("UserName", fullName);

                        if (!string.IsNullOrEmpty(role))
                            context.Session.SetString("RoleId", role);

                        context.Session.SetString("JwtToken", token);
                    }
                }
                catch
                {
                    context.Response.Cookies.Delete("jwt_token");
                    context.Session.Clear();
                    context.User = new ClaimsPrincipal(new ClaimsIdentity()); // reset
                }
            }

            // Nếu không có token, reset
            if (string.IsNullOrEmpty(token))
            {
                context.Session.Clear();
                context.User = new ClaimsPrincipal(new ClaimsIdentity());
            }

            await _next(context);
            Console.WriteLine("=== JWT MIDDLEWARE END ===");
        }
    }
}