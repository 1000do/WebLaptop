//Infrastructure/Repositories/ProductRepository.cs
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{

    public class ProductRepository : IProductRepository
    {
        private readonly LTShop232Context _context;

        public ProductRepository(LTShop232Context context)
        {
            _context = context;
        }

        public IQueryable<Product> Query()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Cpu)
                .Include(p => p.Color)
                .Include(p => p.ProductType)
                .Include(p => p.ProductImages)
                .AsNoTracking();
        }
        public async Task<List<Product>> GetAllAsync()
            => await _context.Products.Include(p => p.Category)
            .Include(p => p.ProductType)
            .Include(p => p.Cpu)
            .Include(p => p.Color)
            .Include(p => p.ProductImages)
            .AsNoTracking()
            .ToListAsync();

        public async Task<Product?> GetByIdAsync(int id)
            => await _context.Products
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.ProductId == id);
        /// <summary>
        /// Khối Code lấy danh sách cho Filter và Search
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>

        // Lấy danh sách sản phẩm theo CategoryId
        public async Task<List<Product>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Products
                                 .Where(p => p.CategoryId == categoryId)
                                 .ToListAsync();
        }
        // Lấy danh sách sản phẩm theo nhu cầu ProductTypeId
        public async Task<List<Product>> GetByProductTypeIdAsync(string productTypeId)
        {
            return await _context.Products
                                 .Where(p => p.TypeId.Equals(productTypeId))
                                 .ToListAsync();
        }

        // Lấy danh sách sản phẩm theo tên (tìm kiếm) 
        public async Task<List<Product>> GetByNameAsync(string name)
        {
            return await _context.Products
                                 .Where(p => p.Name.Contains(name))
                                 .ToListAsync();
        }
        // Lấy danh sách sản phẩm theo khoảng giá
        public async Task<List<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Products
                                 .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                                 .ToListAsync();
        }
        // Lấy danh sách sản phẩm theo hãng (Company)
        public async Task<List<Product>> GetByCompanyAsync(string brand)
        {
            return await _context.Products
                                 .Where(p => p.Company.Equals(brand))
                                 .ToListAsync();
        }
        // Lấy danh sách sản phẩm theo màu sắc (Color)
        public async Task<List<Product>> GetByColorAsync(string color)
        {
            return await _context.Products
                                 .Where(p => p.ColorId.Equals(color))
                                 .ToListAsync();
        }
        // Lấy danh sách sản phẩm theo CPU (Hiệu năng)
        public async Task<List<Product>> GetByCpuAsync(string cpu)
        {
            return await _context.Products
                                 .Where(p => p.CpuId.Equals(cpu))
                                 .ToListAsync();
        }



        /// <summary>
        /// Khối CRUD
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Product product)
        {
            await _context.SaveChangesAsync();
           
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            // Lưu tất cả các thay đổi (Add, Update, Remove) vào DB.
            return await _context.SaveChangesAsync();
        }



        public async Task DecreaseStockAsync(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                int currentStock = product.Stock; // Nếu null thì xem như 0
                product.Stock = Math.Max(0, currentStock - quantity);
                await _context.SaveChangesAsync();
            }
        }

        // ✅ Tăng lại số lượng tồn kho (nếu đơn bị hủy)
        public async Task IncreaseStockAsync(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.Stock += quantity;
                await _context.SaveChangesAsync();
            }
        }

    }

}
