using Application.Common.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Application.IServices
{
    public interface IProductService
    {
        Task<List<ProductViewDto>> GetAllAsync();
        Task<ProductViewDto?> GetByIdAsync(int id);
        Task CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(ProductUpdateDto dto);
        Task DeleteAsync(int id);


      

    }
}
