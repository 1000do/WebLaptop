namespace Application.Services
{
    public class ColorService : IColorService
    {
        private readonly IColorRepository _repo;

        public ColorService(IColorRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ColorDto>> GetAllAsync()
        {
            var colors = await _repo.GetAllAsync();

            return colors.Select(c => new ColorDto
            {
                ColorId = c.ColorId,
                Name = c.Name,
                HexCode = c.HexCode
            }).ToList();
        }

        public async Task<ColorDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            return new ColorDto
            {
                ColorId = entity.ColorId,
                Name = entity.Name,
                HexCode = entity.HexCode
            };
        }

        public async Task<ColorDto> CreateAsync(ColorDto dto)
        {
            var entity = new Color
            {
                Name = dto.Name,
                HexCode = dto.HexCode
            };

            await _repo.AddAsync(entity);

            dto.ColorId = entity.ColorId;
            return dto;
        }

        public async Task<bool> UpdateAsync(ColorDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.ColorId);
            if (entity == null) return false;

            entity.Name = dto.Name;
            entity.HexCode = dto.HexCode;

            await _repo.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            await _repo.DeleteAsync(entity);
            return true;
        }
    }
}
