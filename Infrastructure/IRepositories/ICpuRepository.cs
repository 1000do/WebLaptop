
using Domain.Entities;

namespace Infrastructure.IRepositories
{
    public interface ICpuRepository
    {
        Task<List<Cpu>> GetAllAsync();
        Task<Cpu?> GetByIdAsync(int id);
        Task AddAsync(Cpu cpu);
        Task UpdateAsync(Cpu cpu);
        Task DeleteAsync(int id);
        Task<bool> CpuExistsAsync(int cpuId);
    }
}
