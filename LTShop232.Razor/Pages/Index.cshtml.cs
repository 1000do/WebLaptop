using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        // chuyển đến trang homepage khi vừa mở
        public IActionResult OnGet()    
        {
            return RedirectToPage("/CustomersArea/HomePage");
        }
    }
}
