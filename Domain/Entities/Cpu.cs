// Project code file locations (maintain this list at the top of each file):
// - Domain\Entities\Cpu.cs

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Cpu
{
    [Key]
    public int CpuId { get; set; }

    [Required]
    public string CpuName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}