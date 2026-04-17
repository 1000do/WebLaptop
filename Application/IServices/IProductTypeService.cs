namespace Application.IServices
{
    public interface IProductTypeService
    {
        Task<List<ProductTypeDto>> GetAllAsync();
        Task<ProductTypeDto?> GetByIdAsync(int id);
        Task<ProductTypeDto> CreateAsync(ProductTypeDto dto);
        Task<bool> UpdateAsync(ProductTypeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
