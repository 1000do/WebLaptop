using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    public decimal Price { get; set; } // Giá tại thời điểm mua
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }

    [ForeignKey("OrderId")]
    public virtual Order Order { get; set; } = null!;
    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; } = null!;
}