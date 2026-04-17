using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Cpus
{
    public class CreateModel : PageModel
    {
        private readonly CpuClient _client;

        public CreateModel(CpuClient client)
        {
            _client = client;
        }

        [BindProperty]
        public CpuDto Cpu { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.CreateAsync(Cpu);
            return RedirectToPage("Index");
        }
    }
}