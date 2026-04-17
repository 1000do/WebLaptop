using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.AdminArea;
using Application.Common.DTOs;

namespace LTShop232.Razor.Pages.AdminArea.Staffs
{
    public class EditModel : PageModel
    {
        private readonly StaffClient _client;

        public EditModel(StaffClient client)
        {
            _client = client;
        }

        [BindProperty]
        public StaffDto Staff { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Staff = await _client.GetByIdAsync(id.Value);

            if (Staff == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.UpdateAsync(Staff.UserId, Staff);

            return RedirectToPage("Index");
        }
    }
}