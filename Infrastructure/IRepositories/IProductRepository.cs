using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.IRepositories
{
    public interface IProductRepository
    {
        IQueryable<Product> Query();

        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);

         Task<List<Product>> GetByCategoryIdAsync(int categoryId);
        // Lấy danh sách sản phẩm theo nhu cầu ProductTypeId
        Task<List<Product>> GetByProductTypeIdAsync(string productTypeId);
        // Lấy danh sách sản phẩm theo tên (tìm kiếm) 
        Task<List<Product>> GetByNameAsync(string name);
        // Lấy danh sách sản phẩm theo khoảng giá
         Task<List<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        // Lấy danh sách sản phẩm theo hãng (Company)
        Task<List<Product>> GetByCompanyAsync(string brand);
        // Lấy danh sách sản phẩm theo màu sắc (Color)
        Task<List<Product>> GetByColorAsync(string color);
        // Lấy danh sách sản phẩm theo CPU (Hiệu năng)
         Task<List<Product>> GetByCpuAsync(string cpu);


        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<int> SaveChangesAsync();
    }
}
