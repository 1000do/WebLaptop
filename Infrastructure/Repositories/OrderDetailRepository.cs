using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Infrastructure.IRepositories;

namespace Infrastructure.Repositories
{
    public class OrderDetailRepository : IOrderDetailRepository
    {
        private readonly LTShop232Context _context;

        public OrderDetailRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task AddAsync(OrderDetail detail)
        {
            await _context.OrderDetails.AddAsync(detail);
        }

        public async Task AddRangeAsync(IEnumerable<OrderDetail> details)
        {
            await _context.OrderDetails.AddRangeAsync(details);
        }

        public async Task<List<OrderDetail>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderDetails
                .Include(od => od.Product)
                .Where(od => od.OrderId == orderId)
                .ToListAsync();
        }
    }
}