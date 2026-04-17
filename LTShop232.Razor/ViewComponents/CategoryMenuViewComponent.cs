using LTShop232.Razor.Services;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;

namespace LTShop232.Razor.ViewComponents
{
    // ✅ ĐÂY LÀ C# CLASS, KHÔNG PHẢI RAZOR PAGE
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly MasterDataClient _client;

        public CategoryMenuViewComponent(MasterDataClient client)
        {
            _client = client;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                // Gọi API lấy danh sách
                var categories = await _client.GetCategoriesAsync();

                if (categories == null) categories = new List<MasterDataVm>();

                return View(categories); // Tìm file Default.cshtml
            }
            catch
            {
                return View(new List<MasterDataVm>());
            }
        }
    }
}