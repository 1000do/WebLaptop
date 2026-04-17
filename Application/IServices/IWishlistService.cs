using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IWishlistService
    {
        Task AddAsync(int userId, int productId);
        Task RemoveAsync(int userId, int productId);
        Task<List<WishlistDto>> GetMyWishlistAsync(int userId);
    }
}
