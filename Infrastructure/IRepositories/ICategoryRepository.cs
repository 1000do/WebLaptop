namespace Infrastructure.IRepositories
{


    public interface ICategoryRepository
    {
        IQueryable<Category> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task AddAsync(Category entity);
        Task DeleteAsync(Category entity);
        Task SaveChangesAsync();

    }
}
