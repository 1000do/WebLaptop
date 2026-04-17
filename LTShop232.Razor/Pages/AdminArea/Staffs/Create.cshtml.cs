using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.AdminArea;
using Application.Common.DTOs;

namespace LTShop232.Razor.Pages.AdminArea.Staffs
{
    public class CreateModel : PageModel
    {
        private readonly StaffClient _client;

        [BindProperty]
        public StaffDto Staff { get; set; } = new();

        [BindProperty]
        public IFormFile? File { get; set; }

        public CreateModel(StaffClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _client.CreateAsync(Staff, File);
            return RedirectToPage("Index");
        }
    }
}