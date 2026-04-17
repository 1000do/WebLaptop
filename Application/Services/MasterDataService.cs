using Application.Common.DTOs;
using Application.IServices;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class MasterDataService : IMasterDataService
    {
        private readonly LTShop232Context _context;

        public MasterDataService(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<List<MasterDataDto>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Select(x => new MasterDataDto
                {
                    Id = x.CategoryId,
                    Name = x.Name
                }).ToListAsync();
        }

        public async Task<List<MasterDataDto>> GetTypesAsync()
        {
            return await _context.ProductTypes
                .Select(x => new MasterDataDto
                {
                    Id = x.TypeId,
                    Name = x.TypeName
                }).ToListAsync();
        }

        public async Task<List<MasterDataDto>> GetColorsAsync()
        {
            return await _context.Colors
                .Select(x => new MasterDataDto
                {
                    Id = x.ColorId,
                    Name = x.Name
                }).ToListAsync();
        }

        public async Task<List<MasterDataDto>> GetCpusAsync()
        {
            return await _context.Cpus
                .Select(x => new MasterDataDto
                {
                    Id = x.CpuId,
                    Name = x.CpuName
                }).ToListAsync();
        }
    }
}
