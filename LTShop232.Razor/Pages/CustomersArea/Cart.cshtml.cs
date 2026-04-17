using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.CustomersArea
{
    public class CartModel : PageModel
    {
        private readonly CartClient _cartClient;

        public CartModel(CartClient cartClient)
        {
            _cartClient = cartClient;
        }

        public CartVm Cart { get; set; } = new();

        public async Task OnGetAsync()
        {
            Cart = await _cartClient.GetMyCartAsync();
        }

        // Handler cập nhật số lượng
        public async Task<IActionResult> OnPostUpdateAsync(int id, int qty)
        {
            if (qty < 1) qty = 1;
            if (qty > 5) qty = 5; // Giới hạn logic server

            await _cartClient.UpdateQuantityAsync(id, qty);
            return RedirectToPage();
        }

        // Handler xóa 1 item
        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            await _cartClient.RemoveItemAsync(id);
            return RedirectToPage();
        }

        // Handler xóa toàn bộ
        public async Task<IActionResult> OnPostClearAsync()
        {
            await _cartClient.ClearCartAsync();
            return RedirectToPage();
        }
    }
}
