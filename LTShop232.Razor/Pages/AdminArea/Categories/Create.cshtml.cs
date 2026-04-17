using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Categories
{
    public class CreateModel : PageModel
    {
        private readonly CategoryClient _client;

        public CreateModel(CategoryClient client)
        {
            _client = client;
        }

        [BindProperty]
        public CategoryDto Category { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            await _client.CreateAsync(Category);
            return RedirectToPage("Index");
        }
    }
}