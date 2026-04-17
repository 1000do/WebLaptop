using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductTypeRepository : IProductTypeRepository
    {
        private readonly LTShop232Context _context;
        public ProductTypeRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductType>> GetAllAsync()
            => await _context.ProductTypes.ToListAsync();

        public async Task<ProductType?> GetByIdAsync(int id)
            => await _context.ProductTypes.FindAsync(id);

        public async Task AddAsync(ProductType entity)
        {
            _context.ProductTypes.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductType entity)
        {
            _context.ProductTypes.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.ProductTypes.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> typeExistsAsync(int typeId)
        {
            return await _context.ProductTypes.AnyAsync(x => x.TypeId == typeId);
        }
    }
}
