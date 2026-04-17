namespace Application.Services
{
    public class CpuService : ICpuService
    {
        private readonly ICpuRepository _repo;

        public CpuService(ICpuRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CpuDto>> GetAllAsync()
        {
            var cpus = await _repo.GetAllAsync();

            return cpus.Select(c => new CpuDto
            {
                CpuId = c.CpuId,
                CpuName = c.CpuName
            }).ToList();
        }

        public async Task<CpuDto?> GetByIdAsync(int id)
        {
            var cpu = await _repo.GetByIdAsync(id);
            if (cpu == null) return null;

            return new CpuDto
            {
                CpuId = cpu.CpuId,
                CpuName = cpu.CpuName
            };
        }

        public async Task<CpuDto> CreateAsync(CpuDto dto)
        {
            var entity = new Cpu
            {
                CpuName = dto.CpuName
            };

            await _repo.AddAsync(entity);

            dto.CpuId = entity.CpuId;
            return dto;
        }

        public async Task<bool> UpdateAsync(CpuDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.CpuId);
            if (entity == null) return false;

            entity.CpuName = dto.CpuName;
            await _repo.UpdateAsync(entity);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _repo.CpuExistsAsync(id))
                return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}
