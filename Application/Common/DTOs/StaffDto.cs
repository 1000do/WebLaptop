using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class StaffDto
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username không được để trống")]
        [StringLength(50)]
        public string Username { get; set; }
        [MinLength(6, ErrorMessage = "Password tối thiểu 6 ký tự")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "SĐT phải 10 số và bắt đầu bằng 0")]
        public string PhoneNumber { get; set; }

        public string? Avatar { get; set; }

        public IFormFile? AvatarFile { get; set; }

        public bool Status { get; set; }
    }
}
