using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly LTShop232Context _context;

        public NotificationRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<List<Notification>> GetAllAsync()
            => await _context.Notifications
                .Include(n => n.User)
                .ToListAsync();

        public async Task<List<Notification>> GetByUserIdAsync(int? userId)
            => await _context.Notifications
                .Where(n => n.UserId == userId || n.UserId == null)
        .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

        public async Task<Notification?> GetByIdAsync(int id)
            => await _context.Notifications.FindAsync(id);

        public async Task AddAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Notification notification)
        {
            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }

}
