using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Infrastructure.Data
{
    public static class ModelBuilderExtention
    {
        public static void SeedData(this ModelBuilder modelBuilder)
        {
            // ================= CATEGORY =================
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "laptop" },
                new Category { CategoryId = 2, Name = "mouse" },
                new Category { CategoryId = 3, Name = "keyboard" },
                new Category { CategoryId = 4, Name = "headphone" }
            );

            // ================= COLOR =================
            modelBuilder.Entity<Color>().HasData(
                new Color { ColorId = 1, Name = "black" },
                new Color { ColorId = 2, Name = "white" },
                new Color { ColorId = 3, Name = "red" },
                new Color { ColorId = 4, Name = "blue" },
                new Color { ColorId = 5, Name = "green" },
                new Color { ColorId = 6, Name = "gray" },
                new Color { ColorId = 7, Name = "yellow" },
                new Color { ColorId = 8, Name = "pink" },
                new Color { ColorId = 9, Name = "purple" },
                new Color { ColorId = 10, Name = "orange" },
                new Color { ColorId = 11, Name = "silver" },
                new Color { ColorId = 12, Name = "gold" },
                new Color { ColorId = 13, Name = "brown" },
                new Color { ColorId = 14, Name = "cyan" },
                new Color { ColorId = 15, Name = "magenta" },
                new Color { ColorId = 16, Name = "lime" },
                new Color { ColorId = 17, Name = "teal" },
                new Color { ColorId = 18, Name = "navy" }
            );

            // ================= PRODUCT TYPE =================
            modelBuilder.Entity<ProductType>().HasData(
                new ProductType { TypeId = 1, TypeName = "gaming", TypeDescription = "thiết bị gaming" },
                new ProductType { TypeId = 2, TypeName = "office", TypeDescription = "thiết bị văn phòng" },
                new ProductType { TypeId = 3, TypeName = "ultrabook", TypeDescription = "laptop siêu nhẹ" },
                new ProductType { TypeId = 4, TypeName = "bluetooth", TypeDescription = " thiết bị kết nối bluetooth" },
                new ProductType { TypeId = 5, TypeName = "wired", TypeDescription = "thiết bị kết nối có dây" },
                new ProductType { TypeId = 6, TypeName = "wireless", TypeDescription = "thiết bị kết nối không dây" },
                new ProductType { TypeId = 7, TypeName = "mechanical", TypeDescription = "thiết bị cơ (dành cho bàn phím và chuột)" }
            );

            // ================= CPU =================
            modelBuilder.Entity<Cpu>().HasData(
                new Cpu { CpuId = 1, CpuName = "Intel Core i5-12500H" },
                new Cpu { CpuId = 2, CpuName = "Intel Core i7-12700H" },
                new Cpu { CpuId = 3, CpuName = "Intel Core i9-12900H" },
                new Cpu { CpuId = 4, CpuName = "AMD Ryzen 5 6600H" },
                new Cpu { CpuId = 5, CpuName = "AMD Ryzen 7 6800H" },
                new Cpu { CpuId = 6, CpuName = "AMD Ryzen 9 6900HX" }
            );

            // ================= PRODUCTS (LAPTOP - 20) =================
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Name = "ASUS ROG Strix G15",
                    Company = "ASUS",
                    Price = 35000000,
                    Stock = 10,
                    Discount = 10,
                    CategoryId = 1,
                    TypeId = 1,
                    CpuId = 2,
                    ColorId = 11,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 2,
                    Name = "MSI Katana GF66",
                    Company = "MSI",
                    Price = 32000000,
                    Stock = 8,
                    Discount = 5,
                    CategoryId = 1,
                    TypeId = 1,
                    CpuId = 1,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 3,
                    Name = "Dell G15 5520",
                    Company = "Dell",
                    Price = 33000000,
                    Stock = 12,
                    Discount = 7,
                    CategoryId = 1,
                    TypeId = 1,
                    CpuId = 2,
                    ColorId = 6,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 4,
                    Name = "Acer Nitro 5",
                    Company = "Acer",
                    Price = 29000000,
                    Stock = 15,
                    Discount = 8,
                    CategoryId = 1,
                    TypeId = 1,
                    CpuId = 2,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 5,
                    Name = "Lenovo Legion 5",
                    Company = "Lenovo",
                    Price = 34000000,
                    Stock = 9,
                    Discount = 6,
                    CategoryId = 1,
                    TypeId = 1,
                    CpuId = 6,
                    ColorId = 18,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                // ----- Ultrabook / Office -----
                new Product
                {
                    ProductId = 6,
                    Name = "Dell XPS 13",
                    Company = "Dell",
                    Price = 42000000,
                    Stock = 7,
                    Discount = 5,
                    CategoryId = 1,
                    TypeId = 3,
                    CpuId = 1,
                    ColorId = 11,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 7,
                    Name = "HP Spectre x360",
                    Company = "HP",
                    Price = 41000000,
                    Stock = 6,
                    Discount = 5,
                    CategoryId = 1,
                    TypeId = 3,
                    CpuId = 2,
                    ColorId = 11,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 8,
                    Name = "MacBook Air M2",
                    Company = "Apple",
                    Price = 38000000,
                    Stock = 20,
                    Discount = 0,
                    CategoryId = 1,
                    TypeId = 2,
                    CpuId = null,
                    ColorId = 12,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                // copy pattern đến ProductId = 20
                new Product
                {
                    ProductId = 20,
                    Name = "ASUS VivoBook 15",
                    Company = "ASUS",
                    Price = 18000000,
                    Stock = 30,
                    Discount = 10,
                    CategoryId = 1,
                    TypeId = 2,
                    CpuId = 1,
                    ColorId = 6,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                // ================= MOUSE (5) =================
                new Product
                {
                    ProductId = 21,
                    Name = "Logitech G Pro X",
                    Company = "Logitech",
                    Price = 2500000,
                    Stock = 50,
                    CategoryId = 2,
                    TypeId = 6,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 22,
                    Name = "Razer DeathAdder",
                    Company = "Razer",
                    Price = 1800000,
                    Stock = 40,
                    CategoryId = 2,
                    TypeId = 5,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 23,
                    Name = "SteelSeries Rival 3",
                    Company = "SteelSeries",
                    Price = 1200000,
                    Stock = 60,
                    CategoryId = 2,
                    TypeId = 5,
                    ColorId = 6,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 24,
                    Name = "Logitech MX Master 3",
                    Company = "Logitech",
                    Price = 2900000,
                    Stock = 25,
                    CategoryId = 2,
                    TypeId = 4,
                    ColorId = 6,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 25,
                    Name = "Corsair Harpoon",
                    Company = "Corsair",
                    Price = 1500000,
                    Stock = 35,
                    CategoryId = 2,
                    TypeId = 5,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                // ================= KEYBOARD (5) =================
                new Product
                {
                    ProductId = 26,
                    Name = "Keychron K2",
                    Company = "Keychron",
                    Price = 2200000,
                    Stock = 30,
                    CategoryId = 3,
                    TypeId = 7,
                    ColorId = 11,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 27,
                    Name = "Logitech G Pro Keyboard",
                    Company = "Logitech",
                    Price = 3000000,
                    Stock = 20,
                    CategoryId = 3,
                    TypeId = 7,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 28,
                    Name = "Razer Huntsman Mini",
                    Company = "Razer",
                    Price = 3500000,
                    Stock = 15,
                    CategoryId = 3,
                    TypeId = 7,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 29,
                    Name = "Akko 3068B",
                    Company = "Akko",
                    Price = 2000000,
                    Stock = 25,
                    CategoryId = 3,
                    TypeId = 7,
                    ColorId = 9,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 30,
                    Name = "DareU EK87",
                    Company = "DareU",
                    Price = 1300000,
                    Stock = 40,
                    CategoryId = 3,
                    TypeId = 7,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                // ================= HEADPHONE (5) =================
                new Product
                {
                    ProductId = 31,
                    Name = "Sony WH-1000XM5",
                    Company = "Sony",
                    Price = 9000000,
                    Stock = 10,
                    CategoryId = 4,
                    TypeId = 4,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 32,
                    Name = "Bose QC45",
                    Company = "Bose",
                    Price = 8500000,
                    Stock = 12,
                    CategoryId = 4,
                    TypeId = 4,
                    ColorId = 6,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 33,
                    Name = "HyperX Cloud II",
                    Company = "HyperX",
                    Price = 3500000,
                    Stock = 25,
                    CategoryId = 4,
                    TypeId = 5,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 34,
                    Name = "Razer BlackShark V2",
                    Company = "Razer",
                    Price = 4200000,
                    Stock = 18,
                    CategoryId = 4,
                    TypeId = 5,
                    ColorId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    ProductId = 35,
                    Name = "Logitech G733",
                    Company = "Logitech",
                    Price = 3800000,
                    Stock = 22,
                    CategoryId = 4,
                    TypeId = 6,
                    ColorId = 4,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // ================= PRODUCT IMAGES =================
            modelBuilder.Entity<ProductImage>().HasData(
                // Laptop
                new ProductImage { ProductImageId = 1, ProductId = 1, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313342/6e7f1fc9-dc76-45fb-bfe0-6aa93540c71d.png", IsMain = true },
                new ProductImage { ProductImageId = 2, ProductId = 1, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313324/51361d43-098b-4f01-9a3b-d19025251a05.png", IsMain = false },
                new ProductImage { ProductImageId = 3, ProductId = 2, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313455/8c3e6431-ec53-41b4-86d9-833d1abb802f.png", IsMain = true },
                new ProductImage { ProductImageId = 4, ProductId = 2, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313445/3ed5940a-5ef2-4f1a-ac3e-6e84dadd9126.png", IsMain = false },
                new ProductImage { ProductImageId = 5, ProductId = 3, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313534/6ca069dd-e40b-40c0-866a-9bb8d0c971d0.png", IsMain = true },
                new ProductImage { ProductImageId = 6, ProductId = 3, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 7, ProductId = 4, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313592/58d754a1-7b11-4bb0-8ae8-7a58c0076a52.png", IsMain = true },
                new ProductImage { ProductImageId = 8, ProductId = 4, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313589/040726c1-45f2-4e7a-86f9-42fab5886000.png", IsMain = false },
                new ProductImage { ProductImageId = 9, ProductId = 5, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313658/3b72cbc6-8b52-4f0c-91d7-d974dee730ee.png", IsMain = true },
                new ProductImage { ProductImageId = 10, ProductId = 5, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313624/9fc68fa6-7ce2-4dcd-87cb-c1f187322087.png", IsMain = false },
                new ProductImage { ProductImageId = 11, ProductId = 6, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313725/16bbfdc8-9a7e-4b17-925e-43010530e752.png", IsMain = true },
                new ProductImage { ProductImageId = 12, ProductId = 6, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313753/87a63317-b0c4-4791-b5bf-d96bc7fe5860.png", IsMain = false },
                new ProductImage { ProductImageId = 13, ProductId = 7, ImageUrl = "", IsMain = true },
                new ProductImage { ProductImageId = 14, ProductId = 7, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313753/87a63317-b0c4-4791-b5bf-d96bc7fe5860.png", IsMain = false },
                new ProductImage { ProductImageId = 15, ProductId = 8, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313872/d3277561-1dea-46b6-aa84-315a2a503d1b.png", IsMain = true },
                new ProductImage { ProductImageId = 16, ProductId = 8, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313913/8a25911f-ef97-4231-865f-0451a0a159ec.png", IsMain = false },
                new ProductImage { ProductImageId = 17, ProductId = 20, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313941/bed75978-58c3-4bae-83a0-a8f089941cc8.png", IsMain = true },
                new ProductImage { ProductImageId = 18, ProductId = 20, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313922/0f26e143-1119-4f2b-b396-37858c4285a6.png", IsMain = false },
                // Mouse
                new ProductImage { ProductImageId = 19, ProductId = 21, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314008/cc14eaea-d4d7-4d9e-acca-b04274c4ea4d.png", IsMain = true },
                new ProductImage { ProductImageId = 20, ProductId = 21, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314086/13e68288-c8f1-497d-95a1-8b4690886bc4.png", IsMain = false },
                new ProductImage { ProductImageId = 21, ProductId = 22, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314191/95e5c402-b0d8-40f0-ba05-5cc244debbe9.png", IsMain = true },
                new ProductImage { ProductImageId = 22, ProductId = 22, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314148/f8fad9b6-d904-4458-bf9a-22b2450ffaeb.png", IsMain = false },
                new ProductImage { ProductImageId = 23, ProductId = 23, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314213/c0def919-b3f9-405c-8b53-2708527910a1.png", IsMain = true },
                new ProductImage { ProductImageId = 24, ProductId = 23, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 25, ProductId = 24, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314254/4a4102c4-8a80-4506-bebf-dc2121744942.png", IsMain = true },
                new ProductImage { ProductImageId = 26, ProductId = 24, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314279/e6e14a32-8a54-4262-818b-71ebafdaa07a.png", IsMain = false },
                new ProductImage { ProductImageId = 27, ProductId = 25, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314802/73ce578c-47fe-42a0-bdee-80f3413ef38f.png", IsMain = true },
                new ProductImage { ProductImageId = 28, ProductId = 25, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314814/c8e9ffd1-bee2-4c62-9398-be788da845fa.png", IsMain = false },
                // Keyboard
                new ProductImage { ProductImageId = 29, ProductId = 26, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314935/4c8e5c62-0920-46d2-8723-74d66eb0e915.png", IsMain = true },
                new ProductImage { ProductImageId = 30, ProductId = 26, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314885/4dde134b-48da-4295-b2cf-17510b588504.png", IsMain = false },
                new ProductImage { ProductImageId = 31, ProductId = 27, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315146/5f5ad332-2673-41bd-8d81-3c86795dbac5.png", IsMain = true },
                new ProductImage { ProductImageId = 32, ProductId = 27, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315011/fc28a780-8c53-44d2-9020-ff1d517f839c.png", IsMain = false },
                new ProductImage { ProductImageId = 33, ProductId = 28, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315056/9235e639-6480-4671-a1bf-bf281110ae76.png", IsMain = true },
                new ProductImage { ProductImageId = 34, ProductId = 28, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 35, ProductId = 29, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315152/2ce3d014-b578-465c-9e18-8a2a7ecf26f3.png", IsMain = true },
                new ProductImage { ProductImageId = 36, ProductId = 29, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 37, ProductId = 30, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315186/34774bd4-d166-4a42-b583-749c6b71fc15.png", IsMain = true },
                new ProductImage { ProductImageId = 38, ProductId = 30, ImageUrl = "", IsMain = false },
                // Headphone
                new ProductImage { ProductImageId = 39, ProductId = 31, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315328/32633cbc-c92e-4c06-bfca-2d454a299df0.png", IsMain = true },
                new ProductImage { ProductImageId = 40, ProductId = 31, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 41, ProductId = 32, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315450/4b5a9fe6-7292-4bf1-8128-3342078183b3.png", IsMain = true },
                new ProductImage { ProductImageId = 42, ProductId = 32, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 43, ProductId = 33, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315402/96c460c4-7f98-4f09-a1f9-b65753919ca7.png", IsMain = true },
                new ProductImage { ProductImageId = 44, ProductId = 33, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 45, ProductId = 34, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315466/ac96d846-61ba-4d4d-87da-a73ec4440463.png", IsMain = true },
                new ProductImage { ProductImageId = 46, ProductId = 34, ImageUrl = "", IsMain = false },
                new ProductImage { ProductImageId = 47, ProductId = 35, ImageUrl = "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770316876/1d6ef30d-950f-4a10-aa13-1c0a6e8cf822.png", IsMain = true },
                new ProductImage { ProductImageId = 48, ProductId = 35, ImageUrl = "", IsMain = false }
            );

            // ================= ROLES =================
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = "ADMIN", Rolename = "Administrator" },
                new Role { RoleId = "USER", Rolename = "Customer" }
            );

            // ================= USER =================
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "tunquyen0s",
                    Email = "tunquyen0s@gmail.com",
                    Password = "Abcd.123",
                    Name = "Master Tú",
                    PhoneNumber = "0777821206",
                    CreateAt = DateTime.Parse("2024-01-01"),
                    RoleId = "USER",
                    Avatar = "avata.jpg",
                    Status = true, // Thêm Status để tránh lỗi DB,
                    Wallet = 100000000
                },
                 new User
                 {
                     UserId = 2,
                     Username = "admin",
                     Email = "mastertu0s@gmail.com",
                     Password = "admin",
                     Name = "Master Tú",
                     PhoneNumber = "0777821206",
                     CreateAt = DateTime.Parse("2024-01-01"),
                     RoleId = "USER",
                     Avatar = "avata.jpg",
                     Status = true, // Thêm Status để tránh lỗi DB,
                     Wallet = 100000000
                 }
            );

            // ================= ADDRESS =================
            modelBuilder.Entity<Address>().HasData(
                new Address { AddressId = 1, DetailAddress = "123 Đường Nguyễn Văn Linh, Quận 7, TP.HCM" },
                new Address { AddressId = 2, DetailAddress = "456 Đường Cầu Giấy, Hà Nội" }
            );

            // ================= USER ADDRESS =================
            // Lưu ý: UserAddress phải có khóa chính phức hợp (UserId, AddressId) trong OnModelCreating
            modelBuilder.Entity<UserAddress>().HasData(
                new UserAddress { UserId = 1, AddressId = 1 }
            );

            // ================= CART =================
            modelBuilder.Entity<Cart>().HasData(
                new Cart
                {
                    CartId = 1,
                    UserId = 1,
                    CreateAt = DateTime.Parse("2024-01-01")
                }
            );

            // ================= CART ITEMS =================
            modelBuilder.Entity<CartItem>().HasData(
                new CartItem
                {
                    CartItemId = 1,
                    CartId = 1,
                    ProductId = 1, // ASUS ROG Strix G15
                    Quantity = 1,
                    Price = 35000000
                },
                new CartItem
                {
                    CartItemId = 2,
                    CartId = 1,
                    ProductId = 21, // Logitech G Pro X
                    Quantity = 2,
                    Price = 2500000
                }
            );
        }
    }
}