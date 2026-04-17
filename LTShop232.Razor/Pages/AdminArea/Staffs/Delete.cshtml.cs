using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.AdminArea;

namespace LTShop232.Razor.Pages.AdminArea.Staffs
{
    public class DeleteModel : PageModel
    {
        private readonly StaffClient _client;

        public DeleteModel(StaffClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            await _client.DeleteAsync(id);
            return RedirectToPage("Index");
        }
    }
}