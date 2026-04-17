// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\NotificationDto.cs

namespace Application.Common.DTOs
{
    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public string Title { get; set; } = "";
        public string? Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        //public int? UserId { get; set; }
        public string Role { get; set; } = "";
        public string? Username { get; set; }
    }

}
//