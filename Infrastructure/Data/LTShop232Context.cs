using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class LTShop232Context : DbContext
{
    public LTShop232Context(DbContextOptions<LTShop232Context> options) : base(options) { }

    // --- DbSets ---
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<Address> Addresses { get; set; }
    public virtual DbSet<UserAddress> UserAddresses { get; set; }

    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<ProductType> ProductTypes { get; set; }
    public virtual DbSet<Cpu> Cpus { get; set; }
    public virtual DbSet<Color> Colors { get; set; }

    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderDetail> OrderDetails { get; set; }
    public virtual DbSet<Cart> Carts { get; set; }
    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }
    public virtual DbSet<MethodPayment> MethodPayments { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }
    public virtual DbSet<Wishlist> Wishlists { get; set; }

    public virtual DbSet<ChatRoom> ChatRooms { get; set; }
    public virtual DbSet<ChatMessage> ChatMessages { get; set; }
    public virtual DbSet<Notification> Notifications { get; set; }
    public virtual DbSet<ProductImage> ProductImages { get; set; }

    // --- CẤU HÌNH FLUENT API ---
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Cấu hình Composite Keys (Khóa phức hợp)
        modelBuilder.Entity<Wishlist>().HasKey(w => new { w.UserId, w.ProductId });
        modelBuilder.Entity<UserAddress>().HasKey(ua => new { ua.UserId, ua.AddressId });



        // 2. Cấu hình Precision cho tiền tệ (Tránh lỗi decimal warning)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.ClrType.GetProperties()
                .Where(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?));

            foreach (var property in properties)
            {
                modelBuilder.Entity(entityType.Name)
                    .Property(property.Name)
                    .HasColumnType("decimal(18,2)");
            }
        }






        // Cấu hình Quan hệ 1-N giữa Product và ProductImage với Cascade Delete
        modelBuilder.Entity<ProductImage>(
            entity =>
            {
                entity.ToTable("ProductImages");
                entity.HasOne(pi => pi.Product)
    .WithMany(p => p.ProductImages)
    .HasForeignKey(pi => pi.ProductId)
    .OnDelete(DeleteBehavior.Cascade);
            });

        // ❗ MỖI PRODUCT CHỈ CÓ 1 MAIN IMAGE
        modelBuilder.Entity<ProductImage>()
            .HasIndex(pi => new { pi.ProductId, pi.IsMain })
            .HasFilter("[IsMain] = 1")
            .IsUnique();


        // Cấu hình Quan hệ 1-N giữa Category và Product với Restrict Delete
        modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany(c => c.Products)
    .HasForeignKey(p => p.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);

        // Cấu hình Quan hệ 1-N giữa ProductType và Product với Restrict Delete
        modelBuilder.Entity<Product>()
    .HasOne(p => p.ProductType)
    .WithMany(t => t.Products)
    .HasForeignKey(p => p.TypeId)
    .OnDelete(DeleteBehavior.Restrict);

        // Cấu hình Quan hệ 1-N giữa Cpu và Product với SetNull Delete
        modelBuilder.Entity<Product>()
    .HasOne(p => p.Cpu)
    .WithMany(c => c.Products)
    .HasForeignKey(p => p.CpuId)
    .OnDelete(DeleteBehavior.Restrict)
    .IsRequired(false); // 🔥 cho phép null

        // Cấu hình Quan hệ 1-N giữa Color và Product với SetNull Delete
        modelBuilder.Entity<Product>()
    .HasOne(p => p.Color)
    .WithMany(c => c.Products)
    .HasForeignKey(p => p.ColorId)
    .OnDelete(DeleteBehavior.SetNull);

        // Cấu hình Quan hệ 1-N giữa Order và OrderDetail với Cascade Delete
        modelBuilder.Entity<OrderDetail>()
    .HasOne(od => od.Order)
    .WithMany(o => o.OrderDetails)
    .HasForeignKey(od => od.OrderId)
    .OnDelete(DeleteBehavior.Cascade);

        // Cấu hình Quan hệ 1-N giữa Product và OrderDetail với Restrict Delete (KHÔNG cascade)
        modelBuilder.Entity<OrderDetail>()
    .HasOne(od => od.Product)
    .WithMany(p => p.OrderDetails)
    .HasForeignKey(od => od.ProductId)
    .OnDelete(DeleteBehavior.Restrict);

        // Cấu hình Quan hệ 1-N giữa Product và Review với Cascade Delete
        modelBuilder.Entity<Review>()
    .HasOne(r => r.Product)
    .WithMany(p => p.Reviews)
    .HasForeignKey(r => r.ProductId)
    .OnDelete(DeleteBehavior.Cascade);  // Xóa Order xóa luôn chi tiết


        // Cấu hình Quan hệ đặc biệt (Tránh vòng lặp Delete Cascade)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict); // Xóa Role không xóa User

        // Cấu hình Quan hệ N-N giữa User và Address qua UserAddress
        modelBuilder.Entity<UserAddress>()
    .HasKey(ua => new { ua.UserId, ua.AddressId });

        modelBuilder.Entity<UserAddress>()
            .HasOne(ua => ua.User)
            .WithMany(u => u.UserAddresses)
            .HasForeignKey(ua => ua.UserId);

        modelBuilder.Entity<UserAddress>()
            .HasOne(ua => ua.Address)
            .WithMany(a => a.UserAddresses)
            .HasForeignKey(ua => ua.AddressId);

        // Cấu hình Precision cụ thể cho các trường tiền tệ tránh lỗi decimal warning 
        modelBuilder.Entity<Product>()
    .Property(p => p.Price)
    .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.Discount)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CartItem>()
            .Property(ci => ci.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<User>()
            .Property(u => u.Wallet)
            .HasPrecision(18, 2);
        /////






        // 4. Seeding Data (Dữ liệu mẫu)
        modelBuilder.SeedData();
    }


}