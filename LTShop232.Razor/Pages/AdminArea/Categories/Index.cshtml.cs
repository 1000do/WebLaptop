using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Categories
{
    public class IndexModel : PageModel
    {
        private readonly CategoryClient _client;

        public IndexModel(CategoryClient client)
        {
            _client = client;
        }

        public List<CategoryDto> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _client.GetAllAsync();
        }

        public async Task OnPostDeleteAsync(int id)
        {
            await _client.DeleteAsync(id);
            Categories = await _client.GetAllAsync();
        }
    }
}