

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly LTShop232Context _context;
        public CartRepository(LTShop232Context context)
        {
            _context = context;
        }
        public async Task<Cart?> GetCartByUserIdAsync(int userId)
        {
            // Bỏ .AsNoTracking() để Entity Framework có thể theo dõi các thay đổi
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product) 
                    .ThenInclude(c => c.ProductImages)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }


        public async Task CreateCartAsync(Cart cart)
        {
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        public async Task AddItemAsync(CartItem item)
        {
            _context.CartItems.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateItemAsync(CartItem item)
        {
            _context.CartItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveItemAsync(CartItem item)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task ClearCartAsync(int userId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
            if (cart != null)
            {
                var items = _context.CartItems.Where(ci => ci.CartId == cart.CartId);
                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
        }

    }
    }
