// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\CpuDto.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class CpuDto
    {
        public int CpuId { get; set; } 
        public string CpuName { get; set; } = string.Empty;
    }
}
