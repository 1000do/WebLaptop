using LTShop232.Razor.Services.AdminArea;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AdminOrderClient _orderClient;

        public IndexModel(AdminOrderClient orderClient)
        {
            _orderClient = orderClient;
        }

        public List<OrderVm> Orders { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? Status { get; set; }

        public async Task OnGetAsync()
        {
            var allOrders = await _orderClient.GetAllAsync();

            Orders = Status.HasValue
                ? allOrders.Where(o => o.Status == Status.Value).ToList()
                : allOrders.ToList();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(int orderId, int status)
        {
            var result = await _orderClient.UpdateStatusAsync(orderId, status);

            if (!result)
                return BadRequest("Update failed");

            return RedirectToPage();
        }
    }
}