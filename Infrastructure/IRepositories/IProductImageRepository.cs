using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.IRepositories
{
    public interface IProductImageRepository
    {
        Task<List<ProductImage>> GetByProductIdAsync(int productId);
        Task AddRangeAsync(List<ProductImage> images);
        Task RemoveRangeAsync(List<ProductImage> images);
        Task SaveChangesAsync();
    }
}
