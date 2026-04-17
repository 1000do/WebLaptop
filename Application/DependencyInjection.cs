// Project code file locations (maintain this list at the top of each file):
// - Application\DependencyInjection.cs

global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;
global using Application.Common.DTOs;
global using Application.IServices;
global using Application.Services;
global using AutoMapper;
global using Domain.Entities;
global using FluentValidation;
global using Infrastructure.IRepositories;
using Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IHomepageService, HomepageService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IMasterDataService, MasterDataService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IWishlistService, WishlistService>();

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IStatisticService, StatisticService>();
            services.AddScoped<IColorService, ColorService>();
            services.AddScoped<ICpuService, CpuService>();
            services.AddScoped<IProductTypeService, ProductTypeService>();
            services.AddScoped<IMomoService, MomoService>();
            services.AddScoped<IPaymentService, VnpayService>();

            services.AddScoped<IMasterDataService, MasterDataService>();

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            //services.AddAutoMapper(typeof(DependencyInjection).Assembly);
            //services.AddAutoMapper(typeof(MappingProfile).Assembly);

            services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
            return services;
        }

    }
}
