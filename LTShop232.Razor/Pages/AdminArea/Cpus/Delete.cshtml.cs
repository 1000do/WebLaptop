using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Cpus
{
    public class DeleteModel : PageModel
    {
        private readonly CpuClient _client;

        public DeleteModel(CpuClient client)
        {
            _client = client;
        }

        [BindProperty]
        public CpuDto Cpu { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var cpu = await _client.GetByIdAsync(id);
            if (cpu == null)
                return NotFound();

            Cpu = cpu;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _client.DeleteAsync(Cpu.CpuId);
            return RedirectToPage("Index");
        }
    }
}