namespace Application.IServices
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);

        // Thêm mới
        Task<CategoryDto> CreateCategoryAsync(CategoryDto dto);

        // Cập nhật
        Task<bool> UpdateCategoryAsync(CategoryDto dto);

        // Xóa
        Task<bool> DeleteCategoryAsync(int id);

    }
}
