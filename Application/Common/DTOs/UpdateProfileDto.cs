using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class UpdateProfileDto
    {
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; } = "";

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "SĐT không được để trống")]
        public string PhoneNumber { get; set; } = "";
    }
}
