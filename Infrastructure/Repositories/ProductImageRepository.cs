using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.IRepositories;
using Microsoft.EntityFrameworkCore;

public class ProductImageRepository : IProductImageRepository
{
    private readonly LTShop232Context _context;

    public ProductImageRepository(LTShop232Context context)
    {
        _context = context;
    }

    public async Task<List<ProductImage>> GetByProductIdAsync(int productId)
        => await _context.ProductImages
            .Where(x => x.ProductId == productId)
            .ToListAsync();

    public async Task AddRangeAsync(List<ProductImage> images)
    {
        _context.ProductImages.AddRange(images);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveRangeAsync(List<ProductImage> images)
    {
        _context.ProductImages.RemoveRange(images);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
