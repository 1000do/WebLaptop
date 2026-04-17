namespace Infrastructure.IRepositories
{
    public interface IColorRepository
    {
        Task<List<Color>> GetAllAsync();
        Task<Color?> GetByIdAsync(int id);
        Task AddAsync(Color color);
        Task UpdateAsync(Color color);
        Task DeleteAsync(Color color);
    }
}
