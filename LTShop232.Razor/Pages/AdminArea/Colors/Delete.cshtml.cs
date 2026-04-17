using Application.Common.DTOs;

using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Colors
{
    public class DeleteModel : PageModel
    {
        private readonly ColorClient _client;

        public DeleteModel(ColorClient client)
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
            await _client.DeleteAsync(Color.ColorId);
            return RedirectToPage("Index");
        }
    }
}