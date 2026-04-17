// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\ColorDto.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class ColorDto
    {
        public int ColorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? HexCode { get; set; }
    }
}
