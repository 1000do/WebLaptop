using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.ProductTypes
{
    public class IndexModel : PageModel
    {
        private readonly ProductTypeClient _client;

        public IndexModel(ProductTypeClient client)
        {
            _client = client;
        }

        public List<ProductTypeDto> Types { get; set; } = new();

        public async Task OnGetAsync()
        {
            Types = await _client.GetAllAsync();
        }
    }
}