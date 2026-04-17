// Project code file locations (maintain this list at the top of each file):
// - Infrastructure\DependencyInjection.cs

global using Domain.Entities;
global using Infrastructure.Data;
global using Infrastructure.IRepositories;
using Infrastructure.Cloudinaries;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
           this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<LTShop232Context>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // đăng kí Repositories
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IColorRepository, ColorRepository>();
            services.AddScoped<ICpuRepository, CpuRepository>();
            services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();

            services.AddScoped<ICloudinaryService, CloudinaryService>();
            services.AddScoped<IWishlistRepository, WishlistRepository>();

            // đọc cấu hình Cloudinary từ appsettings.json
            services.Configure<CloudinarySettings>(options =>
            {
                configuration.GetSection("Cloudinary").Bind(options);
            });
            return services;
        }
    }
}
