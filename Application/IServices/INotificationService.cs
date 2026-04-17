namespace Application.IServices
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetAllAsync();
        Task<List<NotificationDto>> GetByUserAsync(int? userId);
        Task CreateAsync(NotificationDto dto);
        Task MarkAsReadAsync(int id);
        Task DeleteAsync(int id);
        Task<int> GetUnreadCountAsync(int userId);
    }

}
