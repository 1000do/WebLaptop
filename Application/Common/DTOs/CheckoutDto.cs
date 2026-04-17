// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\CartDto.cs
using System.ComponentModel.DataAnnotations;

namespace Application.Common.DTOs
{
    public class CheckoutDto
    {
        public int AddressId { get; set; }

        public string? Note { get; set; }
        public int PaymentMethod { get; set; }   // 🔥 đổi sang int

    }
}