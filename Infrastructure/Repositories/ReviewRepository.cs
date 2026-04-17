using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories
{
        public class ReviewRepository : IReviewRepository
    {
        private readonly LTShop232Context _context;

        public ReviewRepository(LTShop232Context context)
        {
            _context = context;
        }

        public IQueryable<Review> Query()
        {
            return _context.Reviews.AsQueryable();  
        }
        public async Task<List<Review>> GetByProductIdAsync(int productId)
        {
            return await _context.Reviews
           .Include(r => r.User)
           .Where(r => r.ProductId == productId)
           .OrderByDescending(r => r.UpdateAt)
           .ToListAsync();
        }
        public async Task<Review?> GetByIdAsync(int reviewId)
        {
         return await _context.Reviews
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        }

       public async Task AddAsync(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Review review)
        {
            _context.Reviews.Update(review);
          await  _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Review review)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }
      

      
    }
}
