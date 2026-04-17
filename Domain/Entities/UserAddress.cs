using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

// Không cần [Key] ở đây, sẽ cấu hình Composite Key trong Fluent API
public class UserAddress
{
    public int UserId { get; set; }
    public int AddressId { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual Address Address { get; set; } = null!;
}