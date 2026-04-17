using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;
public class User
{
    [Key]
    public int UserId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = null!;

    [MaxLength(255)]
    public string? Password { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [EmailAddress]
    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string PhoneNumber { get; set; } = null!;

    public string? Avatar { get; set; }

    public decimal? Wallet { get; set; } // Precision sẽ cấu hình ở Fluent API

    public bool Status { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.Now;

    [MaxLength(20)]
    public string AuthProvider { get; set; } = "Local"; //google account

    // Foreign Key
    [Required]
    [MaxLength(20)]
    public string RoleId { get; set; } = null!;

    [ForeignKey("RoleId")]
    public virtual Role Role { get; set; } = null!;

    // Navigation
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<UserAddress> UserAddresses { get; set; } = new List<UserAddress>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
}
