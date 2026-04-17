// Project code file locations (maintain this list at the top of each file):
// - Application\Common\DTOs\ChatRoomDto.cs
using System;
using System.Collections.Generic;

namespace Application.Common.DTOs
{
    /// <summary>
    /// DTO hiển thị thông tin phòng chat (cho admin panel)
    /// </summary>
    public class ChatRoomDto
    {
        public string RoomKey { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public List<int> ParticipantIds { get; set; } = new List<int>();
        public int UnreadCount { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}