using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.User
{
    public class AddressCreateModel : PageModel
    {
        private readonly AddressClient _client;

        [BindProperty]
        public string Detail { get; set; } = "";

        public AddressCreateModel(AddressClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> OnPost()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            Console.WriteLine("TOKEN = " + token);

            var uid = HttpContext.Session.GetInt32("UserId");
            if (uid == null) return RedirectToPage("/User/Login");

            //await _client.CreateAsync(uid.Value, Detail);
            await _client.CreateAsync(Detail);
            return RedirectToPage("/User/Address");
        }
    }
}
