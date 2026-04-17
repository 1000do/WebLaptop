using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Pages.CustomersArea.Orders
{
    public class OrderDetailModel : PageModel
    {
        private readonly OrderClient _orderClient;

        public OrderDetailModel(OrderClient orderClient)
        {
            _orderClient = orderClient;
        }

        public OrderVm? Order { get; set; }

        public int Index { get; set; }

        public async Task<IActionResult> OnGetAsync(int id, int index)
        {
            Index = index;

            Order = await _orderClient.GetOrderDetailAsync(id);

            if (Order == null)
                return RedirectToPage("./Index");

            return Page();
        }

        public async Task<IActionResult> OnPostCancelAsync(int id, int index)
        {
            await _orderClient.CancelOrderAsync(id);

            return RedirectToPage("./Index");
        }
    }
}