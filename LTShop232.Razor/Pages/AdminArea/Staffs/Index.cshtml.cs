using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.AdminArea;
using Application.Common.DTOs;

namespace LTShop232.Razor.Pages.AdminArea.Staffs
{
    public class IndexModel : PageModel
    {
        private readonly StaffClient _staffClient;

        public List<StaffDto> Staffs { get; set; } = new();

        public IndexModel(StaffClient staffClient)
        {
            _staffClient = staffClient;
        }

        public async Task OnGetAsync()
        {
            Staffs = await _staffClient.GetAllAsync();
        }
    }
}