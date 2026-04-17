using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Role
{
    [Key]
    [MaxLength(20)] // Khóa chính dạng string ngắn gọn
    public string RoleId { get; set; } = null!;

    [MaxLength(50)]
    public string? Rolename { get; set; }

    [MaxLength(255)]
    public string? Description { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}

