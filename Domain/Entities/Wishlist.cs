using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;
    [Table("Wishlist")]
    public class Wishlist
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
