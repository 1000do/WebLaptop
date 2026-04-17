using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.CustomersArea
{
    public class ProductListModel : PageModel
    {
        private readonly HomepageClient _client;

        public ProductListModel(HomepageClient client)
        {
            _client = client;
        }

        public ProductPageVm Vm { get; set; } = new();

        // Dùng để giữ lại từ khóa cho các nút Phân trang (Trang 1, 2, 3...)
        public string? CurrentKeyword { get; set; }

        // string? keyword (để nhận /ProductList?keyword=a)
        public async Task<IActionResult> OnGetAsync(int? id, string? keyword, int p = 1)
        {
            CurrentKeyword = keyword;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Nếu người dùng đang Search
                var data = await _client.GetProductsBySearchAsync(keyword, p, 12);
                if (data != null) Vm = data;
            }
            else if (id.HasValue && id.Value > 0)
            {
                // Nếu người dùng bấm từ Danh mục
                var data = await _client.GetProductsByCategoryAsync(id.Value, p, 12);
                if (data != null) Vm = data;
            }
            else
            {
                // Truy cập URL tào lao (không id, không keyword)
                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}