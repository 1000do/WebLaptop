namespace Infrastructure.IRepositories
{
    public interface INotificationRepository
    {
        Task<List<Notification>> GetAllAsync();
        Task<List<Notification>> GetByUserIdAsync(int? userId);
        Task<Notification?> GetByIdAsync(int id);

        Task AddAsync(Notification notification);
        Task DeleteAsync(Notification notification);
        Task<int> SaveChangesAsync();
    }

}
