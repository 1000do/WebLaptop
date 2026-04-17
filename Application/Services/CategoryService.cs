namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var entities = _repo.GetAllCategoriesAsync();

            return entities.Select(c => new CategoryDto
            {
                Id = c.CategoryId,
                Name = c.Name
            });
        }
        // GET BY ID
        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var entity = await _repo.GetCategoryByIdAsync(id);
            if (entity == null) return null;

            return new CategoryDto
            {
                Id = entity.CategoryId,
                Name = entity.Name
            };
        }

        // CREATE
        public async Task<CategoryDto> CreateCategoryAsync(CategoryDto dto)
        {
            var entity = new Category
            {
                Name = dto.Name
            };
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            dto.Id = entity.CategoryId;
            return dto;
        }

        // UPDATE
        public async Task<bool> UpdateCategoryAsync(CategoryDto dto)
        {
            var entity = await _repo.GetCategoryByIdAsync(dto.Id);
            if (entity == null) return false;

            entity.Name = dto.Name;
            await _repo.SaveChangesAsync();
            return true;
        }

        // DELETE
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var entity = await _repo.GetCategoryByIdAsync(id);
            if (entity == null) return false;

            await _repo.DeleteAsync(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

    }
}
