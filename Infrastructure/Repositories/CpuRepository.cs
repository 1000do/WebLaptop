using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.IRepositories;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CpuRepository : ICpuRepository
    {
        private readonly LTShop232Context _context;

        public CpuRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<List<Cpu>> GetAllAsync()
        {
            return await _context.Cpus.ToListAsync();
        }

        public async Task<Cpu?> GetByIdAsync(int id)
        {
            return await _context.Cpus.FirstOrDefaultAsync(c => c.CpuId == id);
        }

        public async Task AddAsync(Cpu cpu)
        {
            _context.Cpus.Add(cpu);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cpu cpu)
        {
            _context.Cpus.Update(cpu);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var cpu = await _context.Cpus.FirstOrDefaultAsync(c => c.CpuId == id);
            if (cpu != null)
            {
                _context.Cpus.Remove(cpu);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CpuExistsAsync(int cpuId)
        {
            return await _context.Cpus.AnyAsync(x => x.CpuId == cpuId);
        }
    }
}
