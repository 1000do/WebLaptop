// Project code file locations (maintain this list at the top of each file):
// - Application\Mappings\MappingProfile.cs

using Application.Common.DTOs;
using AutoMapper;
using CloudinaryDotNet.Core;
using Domain.Entities;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {    // =========================
             // MASTER DATA
             // =========================
            CreateMap<Category, MasterDataDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.CategoryId))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Name));

            CreateMap<ProductType, MasterDataDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.TypeId))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.TypeName));

            CreateMap<Cpu, MasterDataDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.CpuId))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.CpuName));

            CreateMap<Color, MasterDataDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.ColorId))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Name));




            // =========================
            // ENTITY -> VIEW DTO
            // =========================
            CreateMap<Product, ProductViewDto>()
                .ForMember(d => d.CategoryName,
                    o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.ProductTypeName,
                    o => o.MapFrom(s => s.ProductType != null ? s.ProductType.TypeName : null))
                .ForMember(d => d.CpuName,
                    o => o.MapFrom(s => s.Cpu != null ? s.Cpu.CpuName : null))
                .ForMember(d => d.ColorName,
                    o => o.MapFrom(s => s.Color != null ? s.Color.Name : null))

                .ForMember(d => d.MainImage,
    o => o.MapFrom(s =>
        s.ProductImages != null && s.ProductImages.Any(x => x.IsMain)
            ? s.ProductImages.First(x => x.IsMain).ImageUrl
            : null))
                .ForMember(d => d.Images,
        o => o.MapFrom(s =>
            s.ProductImages != null
                ? s.ProductImages.Select(x => x.ImageUrl)
                : Enumerable.Empty<string>()));

            // =========================
            // CREATE DTO -> ENTITY
            // =========================
            CreateMap<ProductCreateDto, Product>()
                .ForMember(d => d.ProductId, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())

                // ❌ Navigation
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.ProductType, o => o.Ignore())
                .ForMember(d => d.Cpu, o => o.Ignore())
                .ForMember(d => d.Color, o => o.Ignore())
                .ForMember(d => d.ProductImages, o => o.Ignore())
                .ForMember(d => d.OrderDetails, o => o.Ignore())
                .ForMember(d => d.CartItems, o => o.Ignore())
                .ForMember(d => d.Reviews, o => o.Ignore());

            // =========================
            // UPDATE DTO -> ENTITY
            // =========================
            CreateMap<ProductUpdateDto, Product>()
                .ForMember(d => d.ProductId, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())

                // 🚫 FK xử lý bằng tay
                .ForMember(d => d.CategoryId, o => o.Ignore())
                .ForMember(d => d.TypeId, o => o.Ignore())
                .ForMember(d => d.CpuId, o => o.Ignore())
                .ForMember(d => d.ColorId, o => o.Ignore())

                // 🚫 Navigation
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.ProductType, o => o.Ignore())
                .ForMember(d => d.Cpu, o => o.Ignore())
                .ForMember(d => d.Color, o => o.Ignore())
                .ForMember(d => d.ProductImages, o => o.Ignore())
                .ForMember(d => d.OrderDetails, o => o.Ignore())
                .ForMember(d => d.CartItems, o => o.Ignore())
                .ForMember(d => d.Reviews, o => o.Ignore());


            // =========================
            // CART MAPPINGS
            // =========================
            CreateMap<Cart, CartDto>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems));

            CreateMap<CartItem, CartItemDto>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
                .ForMember(d => d.ProductImage
                , o => o.MapFrom(s => s.Product.ProductImages.FirstOrDefault(x => x.IsMain) != null
                    ? s.Product.ProductImages.FirstOrDefault(x => x.IsMain)!.ImageUrl
                    : (s.Product.ProductImages.FirstOrDefault() != null? s.Product.ProductImages.First().ImageUrl : null)));


            CreateMap<OrderDetail, OrderDetailDto>()
     .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId))
     .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
     .ForMember(d => d.Price, o => o.MapFrom(s => s.Price))
     .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity))

     // 🔥 THÊM DÒNG NÀY
     .ForMember(d => d.ProductImage, o => o.MapFrom(s =>
         s.Product.ProductImages
             .Where(i => i.IsMain)
             .Select(i => i.ImageUrl)
             .FirstOrDefault()
     ));

            CreateMap<Order, OrderDto>()
                .ForMember(d => d.AddressId, o => o.MapFrom(s => s.OrderAddressId))
                .ForMember(d => d.OrderDetails, o => o.MapFrom(s => s.OrderDetails))

                // 🔥 Lấy từ bảng User
                .ForMember(d => d.Email, o => o.MapFrom(s => s.User.Email))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.User.PhoneNumber))
                .ForMember(d => d.ReceiverName, o => o.MapFrom(s => s.User.Name))

                // Những cái chưa dùng thì ignore
                .ForMember(d => d.Address, o => o.Ignore())
                .ForMember(d => d.PaymentMethod, o => o.Ignore())
                .ForMember(d => d.ProductImage, o => o.Ignore())
                .ForMember(d => d.Items, o => o.Ignore());

            // =========================
            // REVIEW MAPPINGS
            // =========================
            CreateMap<Review, ReviewDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User.Name))
                .ForMember(d => d.UserAvatar, o => o.MapFrom(s => s.User.Avatar));

        }
    }
}
