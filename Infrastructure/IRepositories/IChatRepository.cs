using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Infrastructure.IRepositories
{
    public interface IChatRepository
    {
        /// <summary>
        /// Lấy hoặc tạo phòng chat giữa hai user bất kỳ (VD: customer & staff)
        /// </summary>
        Task<ChatRoom> GetOrCreateRoomAsync(string roomKey);

        /// <summary>
        /// Lấy thông tin phòng chat theo RoomKey
        /// </summary>
        Task<ChatRoom?> GetRoomByKeyAsync(string roomKey);

        /// <summary>
        /// Thêm tin nhắn mới vào DB
        /// </summary>
        Task AddMessageAsync(ChatMessage message);

        /// <summary>
        /// Lấy danh sách tin nhắn mới nhất trong phòng (mặc định 50)
        /// </summary>
        Task<List<ChatMessage>> GetLastMessagesAsync(int roomId, int take = 50);
    }
}
