// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\AddressDto.cs

using System;

namespace Application.Common.DTOs
{
    public class MomoPaymentRequestDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string OrderInfo { get; set; }
    }
}
