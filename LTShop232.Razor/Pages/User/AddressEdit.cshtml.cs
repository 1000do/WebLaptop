using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.User
{
    public class AddressEditModel : PageModel
    {
        private readonly AddressClient _client;

        [BindProperty]
        public int AddressId { get; set; }

        [BindProperty]
        public string Detail { get; set; } = "";

        public AddressEditModel(AddressClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            var uid = HttpContext.Session.GetInt32("UserId");
            if (uid == null)
                return RedirectToPage("/User/Login");

            //var a = await _client.GetOneAsync(uid.Value, id);
            var a = await _client.GetOneAsync(id);
            if (a == null)
                return RedirectToPage("/User/Address");

            AddressId = a.AddressId;
            Detail = a.DetailAddress;

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            await _client.UpdateAsync(AddressId, Detail);
            return RedirectToPage("/User/Address");
        }
    }
}
