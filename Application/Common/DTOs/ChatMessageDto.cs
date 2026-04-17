// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\ChatMessageDto.cs

using System;

namespace Application.Common.DTOs
{
    public class ChatMessageDto
    {
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public UserInfoDto Sender { get; set; } = new UserInfoDto();
    }
}
