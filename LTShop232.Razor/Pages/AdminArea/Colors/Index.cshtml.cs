using Application.Common.DTOs;

using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Colors
{
    public class IndexModel : PageModel
    {
        private readonly ColorClient _client;

        public IndexModel(ColorClient client)
        {
            _client = client;
        }

        // ?? QUAN TR?NG: Ph?i có dòng này
        public List<ColorDto> Colors { get; set; } = new();

        public async Task OnGetAsync()
        {
            Colors = await _client.GetAllAsync();
        }
    }
}