namespace Application.IServices
{
    public interface ICpuService
    {
        Task<List<CpuDto>> GetAllAsync();
        Task<CpuDto?> GetByIdAsync(int id);
        Task<CpuDto> CreateAsync(CpuDto dto);
        Task<bool> UpdateAsync(CpuDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
