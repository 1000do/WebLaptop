using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface ICartService
    {
        Task AddToCartAsync(int userId, AddToCartDto dto);
        // Thêm vào Interface ICartService
        Task UpdateQuantityAsync(int userId, int productId, int quantity);
        Task RemoveItemAsync(int userId, int productId);
        Task<CartDto> GetCartAsync(int userId);
        Task<int> GetCartCountAsync(int userId);
        Task ClearCartAsync(int userId);
    }
}
