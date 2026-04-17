using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.ProductTypes
{
    public class EditModel : PageModel
    {
        private readonly ProductTypeClient _client;

        public EditModel(ProductTypeClient client)
        {
            _client = client;
        }

        [BindProperty]
        public ProductTypeDto Type { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var type = await _client.GetByIdAsync(id);
            if (type == null)
                return NotFound();

            Type = type;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.UpdateAsync(Type);
            return RedirectToPage("Index");
        }
    }
}