using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;
public class ProductType
{
    [Key]
    public int TypeId { get; set; } 

    [Required]
    [MaxLength(100)]
    public string TypeName { get; set; } = null!;

    public string? TypeDescription { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}