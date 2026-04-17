using Application.Common.DTOs;
using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.CustomersArea.Notifications
{
    public class IndexModel : PageModel
    {
        private readonly CustomerNotificationClient _client;

        public IndexModel(CustomerNotificationClient client)
        {
            _client = client;
        }

        public List<NotificationDto> Notifications { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId.HasValue)
                Notifications = await _client.GetByUserAsync(userId.Value);
        }

        public async Task<IActionResult> OnPostReadAsync(int id)
        {
            await _client.MarkAsReadAsync(id);
            return RedirectToPage();
        }
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _client.DeleteAsync(id);
            return RedirectToPage();
        }
    }
}