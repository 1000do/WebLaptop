using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Services
{
    public class MasterDataClient
    {
        private readonly HttpClient _http;
        public MasterDataClient(ApiClient api)
        {
            _http = api.Http;
        }

        private async Task<List<MasterDataVm>> SafeGetAsync(string url)
        {
            try
            {
                return await _http.GetFromJsonAsync<List<MasterDataVm>>(url) ?? new();
            }
            catch
            {
                return new();
            }
        }

        public Task<List<MasterDataVm>> GetCategoriesAsync() => SafeGetAsync("api/masterData/categories");
        public Task<List<MasterDataVm>> GetTypesAsync() => SafeGetAsync("api/masterData/types");
        public Task<List<MasterDataVm>> GetColorsAsync() => SafeGetAsync("api/masterData/colors");
        public Task<List<MasterDataVm>> GetCpusAsync() => SafeGetAsync("api/masterData/cpus");
    }
}
