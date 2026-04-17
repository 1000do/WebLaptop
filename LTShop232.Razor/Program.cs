global using System.Net.Http.Headers;
global using LTShop232.Razor.VMs;
global using Microsoft.AspNetCore.Http;
using LTShop232.Razor.Services;
using LTShop232.Razor.Services.AdminArea;
using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace LTShop232.Razor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddHttpClient<ApiClient>(client =>
            {
                client.BaseAddress = new Uri(
                    builder.Configuration["ApiSettings:BaseUrl"]!
                );
            });
            builder.Services.AddScoped<AuthClient>();
            builder.Services.AddScoped<ProductClient>();
            builder.Services.AddScoped<MasterDataClient>();
            builder.Services.AddScoped<HomepageClient>();

            builder.Services.AddScoped<CartClient>();
            builder.Services.AddScoped<ReviewClient>();
            builder.Services.AddScoped<UserClient>();
            builder.Services.AddScoped<OrderClient>();
            builder.Services.AddScoped<AddressClient>();
            builder.Services.AddScoped<StatisticClient>();
            builder.Services.AddScoped<WishlistClient>();
            builder.Services.AddScoped<StaffClient>();
            builder.Services.AddScoped<AdminOrderClient>();
            builder.Services.AddHttpClient<AdminNotificationClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });

            builder.Services.AddHttpClient<CustomerNotificationClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });
            builder.Services.AddHttpClient<CategoryClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });
            builder.Services.AddHttpClient<ColorClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });
            builder.Services.AddHttpClient<CpuClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });
            builder.Services.AddHttpClient<ProductTypeClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });
            builder.Services.AddHttpClient<AdminOrderClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5257/");
            });
            // Add services to the container.
            builder.Services.AddRazorPages();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
        options.LogoutPath = "/User/Login?handler=Logout";
    });

            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddHttpContextAccessor();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // 🔥 QUAN TRỌNG: static files
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseMiddleware<LTShop232.Razor.Middlewares.JwtCookieMiddleware>();
            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
