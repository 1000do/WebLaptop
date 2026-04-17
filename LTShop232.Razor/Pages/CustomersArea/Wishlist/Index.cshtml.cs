using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.CustomersArea.Wishlist
{
    public class IndexModel : PageModel
    {
        private readonly WishlistClient _wishlistClient;

        public IndexModel(WishlistClient wishlistClient)
        {
            _wishlistClient = wishlistClient;
        }

        public List<ProductViewVm> Items { get; set; } = new();

        public async Task OnGetAsync()
        {
            Items = await _wishlistClient.GetMyWishlistAsync();
        }
    }
}