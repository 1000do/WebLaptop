using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Categories
{
    public class EditModel : PageModel
    {
        private readonly CategoryClient _client;

        public EditModel(CategoryClient client)
        {
            _client = client;
        }

        [BindProperty]
        public CategoryDto Category { get; set; } = new();

        public async Task OnGetAsync(int id)
        {
            Category = await _client.GetByIdAsync(id) ?? new CategoryDto();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _client.UpdateAsync(Category);
            return RedirectToPage("Index");
        }
    }
}