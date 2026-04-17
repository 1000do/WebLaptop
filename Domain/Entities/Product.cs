// Project code file locations (maintain this list at the top of each file):
// - Domain\Entities\Product.cs

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }
    public string? Company { get; set; }
    public string? ImageUrl { get; set; }

    public int Stock { get; set; } = 0;
    public decimal Price { get; set; }
    public decimal? Discount { get; set; } // % giảm giá

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Foreign Keys
    public int CategoryId { get; set; }
    [ForeignKey("CategoryId")]
    public virtual Category Category { get; set; } = null!;

    public int? TypeId { get; set; } = null!;
    [ForeignKey("TypeId")]
    public virtual ProductType? ProductType { get; set; } = null!;

    public int? ColorId { get; set; }
    [ForeignKey("ColorId")]
    public virtual Color? Color { get; set; }

    public int? CpuId { get; set; }
    [ForeignKey("CpuId")]
    public virtual Cpu? Cpu { get; set; }

    // Navigation
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}
