// LTShop232.API/Controllers/HomePageController.cs

using Application.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LTShop232.API.Controllers
{
    [ApiController]
    [Route("api/homepage")]
    public class HomepageController : ControllerBase
    {
        private readonly IHomepageService _service;

        public HomepageController(IHomepageService service)
        {
            _service = service;
        }


        // Trang chủ
        [HttpGet]
        public async Task<IActionResult> Get(int page = 1, int pageSize = 12)
        {
            var data = await _service.GetHomepageDataAsync(page, pageSize);
            return Ok(data);
        }

        // Trang details
        [HttpGet("/api/homepage/product/{id:int}")]
        public async Task<IActionResult> GetProductDetail(int id)
        {
            var data = await _service.GetProductDetailAsync(id);
            if (data == null) return NotFound();
            return Ok(data);    
        }

        //API Get Category
       [HttpGet("/api/homepage/category/{id:int}")]
        public async Task<IActionResult> GetByCategory(int id, int page = 1, int pageSize = 12)
        {
            var data = await _service.GetProductsByCategoryAsync(id, page, pageSize);

            if (data == null) return NotFound("Category not found");

            return Ok(data);
        }
        [HttpGet("search-page")]
        public async Task<IActionResult> SearchPage([FromQuery] string keyword, int page = 1, int pageSize = 12)
        {
            var data = await _service.SearchProductsPaginatedAsync(keyword, page, pageSize);
            return Ok(data);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(new List<object>()); // Trả về mảng rỗng nếu không có từ khóa

            // Gọi service, mặc định lấy 5 kết quả gợi ý
            var data = await _service.SearchProductsAsync(keyword, 5);

            return Ok(data);
        }
    }
}
