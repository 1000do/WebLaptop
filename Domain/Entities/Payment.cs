using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int MethodId { get; set; }

    public int Status { get; set; }

    public int OrderId { get; set; }

    public virtual MethodPayment Method { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
