using Application.Common.DTOs;

using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Colors
{
    public class EditModel : PageModel
    {
        private readonly ColorClient _client;

        public EditModel(ColorClient client)
        {
            _client = client;
        }

        [BindProperty]
        public ColorDto Color { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var color = await _client.GetByIdAsync(id);
            if (color == null)
                return NotFound();

            Color = color;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.UpdateAsync(Color);

            return RedirectToPage("Index");
        }
    }
}