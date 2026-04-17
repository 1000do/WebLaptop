using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class MethodPayment
{
    public int MethodPaymentId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
