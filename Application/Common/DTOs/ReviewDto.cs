using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.DTOs
{
    public class ReviewDto
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserAvatar { get; set; }
        public int Star { get; set; }
        public string? Comment { get; set; }
        public DateTime? UpdateAt { get; set; }

        // Để hiển thị "vừa xong", "2 ngày trước"...
        public string TimeAgo => CalculateTimeAgo(UpdateAt ?? DateTime.Now);

        private string CalculateTimeAgo(DateTime dt)
        {
            var span = DateTime.Now - dt;
            if (span.Days > 365) return $"{span.Days / 365} năm trước";
            if (span.Days > 30) return $"{span.Days / 30} tháng trước";
            if (span.Days > 0) return $"{span.Days} ngày trước";
            if (span.Hours > 0) return $"{span.Hours} giờ trước";
            if (span.Minutes > 0) return $"{span.Minutes} phút trước";
            return "Vừa xong";
        }
    }

    public class ReviewCreateDto
    {
        public int ProductId { get; set; }
        [Range(1, 5, ErrorMessage = "Vui lòng chọn sao từ 1 - 5.")]
        public int Star { get; set; }
        [Required(ErrorMessage = "Bình luận không được để trống.")]
        public string? Comment { get; set; }
    }

    public class  ReviewUpdateDto
    {
        public int ReviewId { get; set; }
        [Range(1, 5, ErrorMessage = "Vui lòng chọn từ 1 đến 5 sao")]
        public int Star { get; set; }
        public string? Comment { get; set; } = string.Empty;
    }
}
