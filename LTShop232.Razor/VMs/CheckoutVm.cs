using System.ComponentModel.DataAnnotations;

namespace LTShop232.Razor.VMs
{
    public class CheckoutVm
    {
        [Required(ErrorMessage = "Vui lòng chọn địa chỉ giao hàng")]
        public string? AddressId { get; set; }

        public string? FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? PhoneNumber { get; set; }

        public string? Note { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        public int PaymentMethod { get; set; }

        public CartVm? Cart { get; set; }
    }
}