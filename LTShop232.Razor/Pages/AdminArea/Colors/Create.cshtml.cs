using Application.Common.DTOs;

using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Colors
{
    public class CreateModel : PageModel
    {
        private readonly ColorClient _client;

        public CreateModel(ColorClient client)
        {
            _client = client;
        }

        [BindProperty]
        public ColorDto Color { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.CreateAsync(Color);

            return RedirectToPage("Index");
        }
    }
}