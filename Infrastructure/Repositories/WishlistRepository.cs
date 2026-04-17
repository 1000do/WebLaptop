using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly LTShop232Context _context;

        public WishlistRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetWishlistAsync(int userId)
        {
            return await _context.Wishlists
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                .Select(w => w.Product)
                .ToListAsync();
        }
        public IQueryable<Wishlist> GetAll()
        {
            return _context.Wishlists.AsQueryable();
        }

        public async Task AddAsync(int userId, int productId)
        {
            bool exists = await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);

            if (!exists)
            {
                var wishlistItem = new Wishlist
                {
                    UserId = userId,
                    ProductId = productId
                };

                _context.Wishlists.Add(wishlistItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveAsync(int userId, int productId)
        {
            var item = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (item != null)
            {
                _context.Wishlists.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int userId, int productId)
        {
            return await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}
