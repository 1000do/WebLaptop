namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly LTShop232Context _context;
        public CategoryRepository(LTShop232Context context)
        {
            _context = context;
        }

        public IQueryable<Category> GetAllCategoriesAsync()
        {
            return _context.Categories
                .AsQueryable();
        }


        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task AddAsync(Category entity)
        {
            await _context.Categories.AddAsync(entity);
        }

        public async Task DeleteAsync(Category entity)
        {
            _context.Categories.Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }

}
