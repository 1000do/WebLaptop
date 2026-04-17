using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepo;

        public WishlistService(IWishlistRepository wishlistRepo)
        {
            _wishlistRepo = wishlistRepo;
        }

        public async Task AddAsync(int userId, int productId)
        {
            var exists = await _wishlistRepo.ExistsAsync(userId, productId);

            if (exists)
                throw new Exception("Sản phẩm đã có trong wishlist");

            await _wishlistRepo.AddAsync(userId, productId);
        }

        public async Task RemoveAsync(int userId, int productId)
        {
            await _wishlistRepo.RemoveAsync(userId, productId);
        }

        public async Task<List<WishlistDto>> GetMyWishlistAsync(int userId)
        {
            var products = await _wishlistRepo.GetWishlistAsync(userId);

            return products.Select(p => new WishlistDto
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                Price = p.Price
            }).ToList();
        }
    }
}
