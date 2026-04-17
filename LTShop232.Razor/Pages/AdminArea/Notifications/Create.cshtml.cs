using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Notifications
{
    public class CreateModel : PageModel
    {
        private readonly AdminNotificationClient _client;

        public CreateModel(AdminNotificationClient client)
        {
            _client = client;
        }

        [BindProperty]
        public NotificationDto Input { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            await _client.CreateAsync(Input);
            return RedirectToPage("Index");
        }
    }
}