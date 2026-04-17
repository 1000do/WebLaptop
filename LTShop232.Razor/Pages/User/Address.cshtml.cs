using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.User
{
    public class AddressModel : PageModel
    {
        private readonly AddressClient _client;

        public List<AddressVm> List = new();

        public AddressModel(AddressClient client)
        {
            _client = client;
        }

        public async Task OnGet()
        {
            var uid = HttpContext.Session.GetInt32("UserId");
            if (uid == null) return;

            //List = await _client.GetByUserAsync(uid.Value);
            List = await _client.GetAddressesAsync();
        }

        public async Task<IActionResult> OnPostDelete(int id)
        {
            await _client.DeleteAsync(id);
            return RedirectToPage();
        }
    }
}
