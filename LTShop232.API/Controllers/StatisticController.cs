using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LTShop232.API.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticController : ControllerBase
    {
        private readonly IStatisticService _service;

        public StatisticController(IStatisticService service)
        {
            _service = service;
        }

        [HttpGet("revenue/{year}")]
        public async Task<IActionResult> GetRevenue(int year)
        {
            var data = await _service.GetRevenueByYearAsync(year);
            return Ok(data);
        }

        [HttpGet("top-product")]
        public async Task<IActionResult> GetTopProduct(int year, int top = 5)
        {
            var data = await _service.GetTopProductsAsync(year, top);
            return Ok(data);
        }

        [HttpGet("export/{year}")]
        public async Task<IActionResult> Export(int year)
        {
            var file = await _service.ExportRevenueToExcelAsync(year);

            return File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Revenue_{year}.xlsx");
        }
        [HttpGet("top-customer")]
        public async Task<IActionResult> GetTopCustomer(int year, int top = 5)
        {
            var data = await _service.GetTopCustomersAsync(year, top);
            return Ok(data);
        }
    }
}