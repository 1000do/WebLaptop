namespace Application.Services
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly IProductTypeRepository _repo;

        public ProductTypeService(IProductTypeRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ProductTypeDto>> GetAllAsync()
        {
            var types = await _repo.GetAllAsync();

            return types.Select(t => new ProductTypeDto
            {
                TypeId = t.TypeId,
                TypeName = t.TypeName,
                TypeDescription = t.TypeDescription
            }).ToList();
        }

        public async Task<ProductTypeDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            return new ProductTypeDto
            {
                TypeId = entity.TypeId,
                TypeName = entity.TypeName,
                TypeDescription = entity.TypeDescription
            };
        }

        public async Task<ProductTypeDto> CreateAsync(ProductTypeDto dto)
        {
            var entity = new ProductType
            {
                TypeName = dto.TypeName,
                TypeDescription = dto.TypeDescription
            };

            await _repo.AddAsync(entity);
            dto.TypeId = entity.TypeId;

            return dto;
        }

        public async Task<bool> UpdateAsync(ProductTypeDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.TypeId);
            if (entity == null) return false;

            entity.TypeName = dto.TypeName;
            entity.TypeDescription = dto.TypeDescription;

            await _repo.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _repo.typeExistsAsync(id))
                return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}
