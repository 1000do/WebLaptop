using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class AddressUpdateDto
    {
        public int AddressId { get; set; }
        public string DetailAddress { get; set; } = "";
    }
}
