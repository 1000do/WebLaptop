using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Notification
{
    [Key]
    public int NotificationId { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Message { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsRead { get; set; } = false;

    // 🔹 Khóa ngoại đến User
    [ForeignKey(nameof(User))]
    public int? UserId { get; set; }   // Cho phép null

    public virtual User? User { get; set; }   // Cho phép null luôn

    public string? ReadByUserIds { get; set; }

}

