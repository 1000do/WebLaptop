namespace Application.IServices
{
    public interface IColorService
    {
        Task<List<ColorDto>> GetAllAsync();
        Task<ColorDto?> GetByIdAsync(int id);
        Task<ColorDto> CreateAsync(ColorDto dto);
        Task<bool> UpdateAsync(ColorDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
