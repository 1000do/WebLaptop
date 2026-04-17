using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;


namespace Application.Services
{
    public class StatisticService : IStatisticService
    {
        private readonly LTShop232Context _context;

        public StatisticService(LTShop232Context context)
        {
            ExcelPackage.License.SetNonCommercialPersonal("LTShop232");

            _context = context;
        }

        // =============================
        // 1️⃣ Revenue theo tháng
        // =============================
        public async Task<List<StatisticDto>> GetRevenueByYearAsync(int year)
        {
            var data = await _context.Orders
                .Where(o => o.Status == 1 && o.CreateAt.Year == year)
                .GroupBy(o => o.CreateAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(x => x.TotalPrice),
                    OrderCount = g.Count()
                })
                .ToListAsync();

            var result = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    var existing = data.FirstOrDefault(x => x.Month == month);
                    return new StatisticDto
                    {
                        Month = month,
                        Revenue = existing?.Revenue ?? 0,
                        OrderCount = existing?.OrderCount ?? 0
                    };
                })
                .ToList();

            return result;
        }

        // =============================
        // 2️⃣ Top sản phẩm
        // =============================
        public async Task<List<TopProductDto>> GetTopProductsAsync(int year, int top)
        {
            var result = await _context.OrderDetails
                .Where(od => od.Order.Status == 1
                             && od.Order.CreateAt.Year == year)
                .GroupBy(od => od.Product.Name)
                .Select(g => new TopProductDto
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(top)
                .ToListAsync();

            return result;
        }

        // =============================
        // 3️⃣ Export Excel
        // =============================
        public async Task<byte[]> ExportRevenueToExcelAsync(int year)
        {
            var data = await GetRevenueByYearAsync(year);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Revenue");

            // Header
            worksheet.Cells[1, 1].Value = "Month";
            worksheet.Cells[1, 2].Value = "Revenue (VND)";
            worksheet.Cells[1, 3].Value = "Order Count";

            using (var range = worksheet.Cells[1, 1, 1, 3])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            int row = 2;

            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.Month;
                worksheet.Cells[row, 2].Value = item.Revenue;
                worksheet.Cells[row, 3].Value = item.OrderCount;

                // Format tiền
                worksheet.Cells[row, 2].Style.Numberformat.Format = "#,##0";

                row++;
            }

            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }
        public async Task<List<TopCustomerDto>> GetTopCustomersAsync(int year, int top)
        {
            var result = await _context.Orders
                .Where(o => o.Status == 1 && o.CreateAt.Year == year)
                .GroupBy(o => new
                {
                    o.User.UserId,
                    o.User.Name,
                    o.User.Avatar
                })
                .Select(g => new TopCustomerDto
                {
                    UserId = g.Key.UserId,
                    Name = g.Key.Name,
                    Avatar = g.Key.Avatar,
                    OrderCount = g.Count(),
                    TotalSpent = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(top)
                .ToListAsync();

            return result;
        }
    }
}