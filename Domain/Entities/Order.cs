using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Order
{
    [Key]
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalPrice { get; set; }

    public int Status { get; set; } // 0: Mới, 1: Đã duyệt, ...
    public int StatusPayment { get; set; }
    public int? StatusTransport { get; set; }

    public string? Note { get; set; }

    [MaxLength(255)]
    public string? OrderAddressId { get; set; } // Lưu địa chỉ giao hàng (snapshot)

    public DateTime CreateAt { get; set; } = DateTime.Now;
    public DateTime? UpdateAt { get; set; }

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}