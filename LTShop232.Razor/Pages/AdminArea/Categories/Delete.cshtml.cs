using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Categories
{
    public class DeleteModel : PageModel
    {
        private readonly CategoryClient _client;

        public DeleteModel(CategoryClient client)
        {
            _client = client;
        }

        [BindProperty]
        public CategoryDto Category { get; set; } = new();

        // Hi?n th? thông tin tr??c khi xoá
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var data = await _client.GetByIdAsync(id);

            if (data == null)
                return RedirectToPage("Index");

            Category = data;
            return Page();
        }

        // Th?c hi?n xoá
        public async Task<IActionResult> OnPostAsync()
        {
            await _client.DeleteAsync(Category.Id);
            return RedirectToPage("Index");
        }
    }
}