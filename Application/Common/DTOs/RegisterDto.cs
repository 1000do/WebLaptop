using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Username không được để trống")]
    [MinLength(3, ErrorMessage = "Username phải >= 3 ký tự")]
    public string Username { get; set; } = "";

        [Required(ErrorMessage = "Password không được để trống")]
        [MinLength(6, ErrorMessage = "Password phải >= 6 ký tự")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; } = "";

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "SĐT không được để trống")]
        public string PhoneNumber { get; set; } = "";
    }
}
