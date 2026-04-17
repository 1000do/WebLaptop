// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\AddressDto.cs

using System;

namespace Application.Common.DTOs
{
    public class MomoPaymentResponseDto
    {
        public string RequestId { get; set; }
        public int ErrorCode { get; set; }
        public string OrderId { get; set; }
        public string Message { get; set; }
        public string PayUrl { get; set; }
    }
}
