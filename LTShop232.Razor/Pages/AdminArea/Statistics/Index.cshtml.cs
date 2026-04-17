using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Statistics
{
    public class IndexModel : PageModel
    {
        private readonly StatisticClient _client;

        public IndexModel(StatisticClient client)
        {
            _client = client;
        }

        public List<StatisticVm> Revenues { get; set; } = new();
        public List<TopProductVm> TopProducts { get; set; } = new();
        public List<TopCustomerVm> TopCustomers { get; set; } = new();

        public int Year { get; set; } = DateTime.Now.Year;

        public string ExportUrl { get; set; } = string.Empty;

        public async Task OnGetAsync(int? year)
        {
            Year = year ?? DateTime.Now.Year;

            Revenues = await _client.GetRevenueAsync(Year);
            TopProducts = await _client.GetTopProductAsync(Year);
            TopCustomers = await _client.GetTopCustomerAsync(Year);
            ExportUrl = _client.GetExportUrl(Year);
        }
    }
}