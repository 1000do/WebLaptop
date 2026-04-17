using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Infrastructure.IRepositories;

namespace Infrastructure.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly LTShop232Context _context;

        public ChatRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<ChatRoom> GetOrCreateRoomAsync(string roomKey)
        {
            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.RoomKey == roomKey);

            if (room == null)
            {
                room = new ChatRoom
                {
                    RoomKey = roomKey,
                    CreatedAt = DateTime.Now
                    // ✅ KHÔNG cần gán UserId nữa
                };
                _context.ChatRooms.Add(room);
                await _context.SaveChangesAsync(); // Lỗi sẽ biến mất ở đây
            }

            return room;
        }

        public async Task<ChatRoom?> GetRoomByKeyAsync(string roomKey)
        {
            return await _context.ChatRooms
                .Include(r => r.Messages)
                .ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync(r => r.RoomKey == roomKey);
        }

        public async Task AddMessageAsync(ChatMessage message)
        {
            try
            {
                Console.WriteLine($"🔵 AddMessageAsync - Room: {message.ChatRoomId}, Sender: {message.SenderId}");

                _context.ChatMessages.Add(message);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Đã lưu message ID: {message.ChatMessageId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ LỖI AddMessageAsync: {ex.Message}");
                Console.WriteLine($"❌ Inner Exception: {ex.InnerException?.Message}");
                throw;
            }
        }

        public async Task<List<ChatMessage>> GetLastMessagesAsync(int roomId, int take = 50)
        {
            return await _context.ChatMessages
                .Where(m => m.ChatRoomId == roomId)
                .Include(m => m.Sender)
                .OrderBy(m => m.SentAt)
                .Take(take)
                .ToListAsync();
        }
    }
}