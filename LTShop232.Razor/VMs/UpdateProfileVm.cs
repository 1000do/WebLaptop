using System.ComponentModel.DataAnnotations;

namespace LTShop232.Razor.VMs
{
    public class UpdateProfileVm
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; } = "";

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "SĐT không được để trống")]
        public string PhoneNumber { get; set; } = "";

        public string? Avatar { get; set; }
    }
}