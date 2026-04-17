using Domain.Entities;

namespace Infrastructure.IRepositories
{
    public interface IProductTypeRepository
    {
        Task<IEnumerable<ProductType>> GetAllAsync();
        Task<ProductType?> GetByIdAsync(int id);
        Task AddAsync(ProductType entity);
        Task UpdateAsync(ProductType entity);
        Task DeleteAsync(int id);
        Task<bool> typeExistsAsync(int typeId);

    }
}
