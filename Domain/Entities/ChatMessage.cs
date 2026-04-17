using System;

namespace Domain.Entities;
    public class ChatMessage
    {
        public int ChatMessageId { get; set; }

        public int ChatRoomId { get; set; }

        public int SenderId { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        // Cho phép null để tránh lỗi bắt buộc khởi tạo
        public virtual ChatRoom? ChatRoom { get; set; }

        public virtual User? Sender { get; set; }
    }
