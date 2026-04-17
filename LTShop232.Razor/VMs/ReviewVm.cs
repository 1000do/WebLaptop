using System.ComponentModel.DataAnnotations;

namespace LTShop232.Razor.VMs
{
    public class ReviewVm
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserAvatar { get; set; }
        public int Star { get; set; }
        public string? Comment { get; set; }
        public string TimeAgo { get; set; } = string.Empty;



    }

    public class ReviewCreateVm
    {
        public int ProductId { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn sao từ 1 - 5.")]
        [Range(1, 5, ErrorMessage = "Vui lòng chọn sao từ 1 - 5.")]
        public int Star { get; set; } = 5;
        [Required(ErrorMessage = "Bình luận không được để trống.")]
        public string? Comment { get; set; } = string.Empty;
    }
    public class ReviewUpdateVm
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }

        [Range(1, 5, ErrorMessage = "Vui lòng chọn sao từ 1 - 5.")]
        public int Star { get; set; } = 5;
        public string? Comment { get; set; } = string.Empty;
    }
}
