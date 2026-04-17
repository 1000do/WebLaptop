using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Cpus
{
    public class IndexModel : PageModel
    {
        private readonly CpuClient _client;

        public IndexModel(CpuClient client)
        {
            _client = client;
        }

        public List<CpuDto> Cpus { get; set; } = new();

        public async Task OnGetAsync()
        {
            Cpus = await _client.GetAllAsync();
        }
    }
}