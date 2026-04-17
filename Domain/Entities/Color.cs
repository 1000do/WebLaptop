// Project code file locations (maintain this list at the top of each file):
// - Domain\Entities\Color.cs

using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class Color
{
    public int ColorId { get; set; }

    public string Name { get; set; } = null!;

    public string? HexCode { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
