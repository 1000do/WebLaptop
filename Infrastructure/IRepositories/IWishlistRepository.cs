using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.IRepositories
{
    public interface IWishlistRepository
    {
        IQueryable<Wishlist> GetAll();


        Task<List<Product>> GetWishlistAsync(int userId);
        Task AddAsync(int userId, int productId);
        Task RemoveAsync(int userId, int productId);
        Task<bool> ExistsAsync(int userId, int productId);
    }
}
