using System;
using System.Collections.Generic;

namespace Domain.Entities;
public class ChatRoom
{
    public int ChatRoomId { get; set; }
    public required string RoomKey { get; set; }
    public DateTime CreatedAt { get; set; }

    // ✅ ĐÃ XÓA UserId - Không cần thuộc về 1 user cụ thể
    public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}