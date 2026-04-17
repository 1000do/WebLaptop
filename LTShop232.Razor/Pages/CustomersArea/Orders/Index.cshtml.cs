using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Pages.CustomersArea.Orders
{
    public class IndexModel : PageModel
    {
        private readonly OrderClient _orderClient;

        public IndexModel(OrderClient orderClient)
        {
            _orderClient = orderClient;
        }

        public List<OrderVm> Orders { get; set; } = new();

        public async Task OnGetAsync()
        {
            Orders = await _orderClient.GetMyOrdersAsync();
        }
    }
}