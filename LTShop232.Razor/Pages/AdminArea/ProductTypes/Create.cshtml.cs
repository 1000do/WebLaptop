using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.ProductTypes
{
    public class CreateModel : PageModel
    {
        private readonly ProductTypeClient _client;

        public CreateModel(ProductTypeClient client)
        {
            _client = client;
        }

        [BindProperty]
        public ProductTypeDto Type { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.CreateAsync(Type);
            return RedirectToPage("Index");
        }
    }
}