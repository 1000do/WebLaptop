using Application.Common.DTOs;
using LTShop232.Razor.Services.AdminArea;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Notifications
{
    public class IndexModel : PageModel
    {
        private readonly AdminNotificationClient _client;

        public IndexModel(AdminNotificationClient client)
        {
            _client = client;
        }

        public List<NotificationDto> Notifications { get; set; } = new();

        public async Task OnGetAsync()
        {
            Notifications = await _client.GetAllAsync();
        }

        public async Task OnPostDeleteAsync(int id)
        {
            await _client.DeleteAsync(id);
            Notifications = await _client.GetAllAsync();
        }
    }
}