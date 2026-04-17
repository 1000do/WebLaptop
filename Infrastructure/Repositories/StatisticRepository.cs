//using Domain.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace Infrastructure.Repositories
//{
//    public class StatisticRepository : IStatisticRepository
//    {
//        private readonly LTShop232Context _context;

//        public StatisticRepository(LTShop232Context context)
//        {
//            _context = context;
//        }

//        // 🟢 Tổng doanh thu
//        public async Task<decimal> GetTotalRevenueAsync()
//        {
//            return await _context.Orders
//                .Where(o => o.StatusPayment == 1&& o.Status ==3)
//                .SumAsync(o => (decimal?)o.TotalPrice) ?? 0;
//        }

//        // 🟢 Tổng số đơn hàng đã thanh toán
//        public async Task<int> GetTotalPaidOrdersAsync()
//        {
//            return await _context.Orders
//                .CountAsync(o => o.StatusPayment == 1 && o.Status == 3);
//        }

//        // 🟢 Lấy danh sách đơn hàng đã thanh toán theo năm
//        public async Task<IEnumerable<Order>> GetPaidOrdersByYearAsync(int year)
//        {
//            return await _context.Orders
//                .Where(o => o.StatusPayment == 1 && o.Status == 3&&
//                            o.CreateAt.HasValue &&
//                            o.CreateAt.Value.Year == year)
//                .ToListAsync();
//        }

//        // 🟢 Lấy sản phẩm bán chạy nhất
//        public async Task<IEnumerable<TopSellingProduct>> GetTopSellingProductsAsync(int top)
//        {
//            return await _context.OrderDetails
//     .Include(od => od.Product) // 👈 Load thông tin sản phẩm
//       .Include(od => od.Order)   // 👈 đảm bảo EF load Order để dùng điều kiện bên dưới
//     .Where(od => od.Order.StatusPayment == 1 && od.Order.Status == 3)
//     .GroupBy(od => od.Product.Name)
//     .Select(g => new TopSellingProduct
//     {
//         ProductName = g.Key,
//         QuantitySold = g.Sum(x => x.Quantity)          
//     })
//     .OrderByDescending(x => x.QuantitySold)
//     .Take(top)
//     .ToListAsync();
//        }
//        }

//    // 🟢 Class hỗ trợ kết quả cho Top Selling Products
//    public class TopSellingProduct
//    {
//        public string ProductName { get; set; } = string.Empty;
//        public int QuantitySold { get; set; }
//    }
//}
