// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\AddressDto.cs

using System;

namespace Application.Common.DTOs
{ 
    public class AddressDto
    {
        public int AddressId { get; set; }
        public string DetailAddress { get; set; }
        public string? ReceiverName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsDefault { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }
    }
    public class AddressDtosmail
    {
        public int AddressId { get; set; }
        public string DetailAddress { get; set; } = string.Empty;
    }
}
