
using Microsoft.AspNetCore.SignalR;

namespace Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly IUserRepository _userRepo;

        public NotificationService(
            INotificationRepository repo,
            IHubContext<NotificationHub> hub,
            IUserRepository userRepo)
        {
            _repo = repo;
            _hub = hub;
            _userRepo = userRepo;
        }

        public async Task<List<NotificationDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(n => new NotificationDto
            {
                NotificationId = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,

            }).ToList();
        }

        public async Task<List<NotificationDto>> GetByUserAsync(int? userId)
        {
            var data = await _repo.GetByUserIdAsync(userId);
            return data.Select(n => new NotificationDto
            {
                NotificationId = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,

            }).ToList();
        }

        public async Task CreateAsync(NotificationDto dto)
        {
            var notification = new Notification
            {
                Title = dto.Title,
                Message = dto.Message,
                CreatedAt = DateTime.Now
            };

            // 🔥 Nếu gửi theo Username
            if (!string.IsNullOrEmpty(dto.Username))
            {
                var user = await _userRepo.GetByUsernameAsync(dto.Username);
                if (user == null) throw new Exception("User not found");

                notification.UserId = user.UserId;
            }

            await _repo.AddAsync(notification);

            // 🔔 REALTIME PUSH
            if (!string.IsNullOrEmpty(dto.Username))
            {
                await _hub.Clients
                    .Group($"USER_{dto.Username}")
                    .SendAsync("ReceiveNotification", dto.Title, dto.Message);
            }

            else if (dto.Role == "ALL")
            {
                await _hub.Clients
                    .All
                    .SendAsync("ReceiveNotification", dto.Title, dto.Message);
            }

            else if (!string.IsNullOrEmpty(dto.Role))
            {
                await _hub.Clients
                    .Group(dto.Role)
                    .SendAsync("ReceiveNotification", dto.Title, dto.Message);
            }
        }

        public async Task MarkAsReadAsync(int id)
        {
            var noti = await _repo.GetByIdAsync(id);
            if (noti == null) return;

            noti.IsRead = true;
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var noti = await _repo.GetByIdAsync(id);
            if (noti == null) return;

            await _repo.DeleteAsync(noti);
        }
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            var data = await _repo.GetByUserIdAsync(userId);
            return data.Count(n => !n.IsRead);
        }
    }

}
//
