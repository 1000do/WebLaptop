using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LTShop232.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // =========================================
        // 1️⃣ CHECKOUT
        // POST: api/order/checkout
        // =========================================
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto)
        {
            try
            {
                int userId = GetUserId();

                if (dto == null)
                    return BadRequest(new { message = "Dữ liệu không hợp lệ" });

                var orderId = await _orderService.CheckoutAsync(userId, dto);

                return Ok(new
                {
                    success = true,
                    message = "Đặt hàng thành công",
                    orderId = orderId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // =========================================
        // 2️⃣ LẤY DANH SÁCH ĐƠN CỦA USER
        // GET: api/order/my-orders
        // =========================================
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            int userId = GetUserId();

            var orders = await _orderService.GetMyOrdersAsync(userId);

            return Ok(orders);
        }
        // =========================================
        // 3️⃣ LẤY CHI TIẾT 1 ĐƠN
        // GET: api/order/{id}
        // =========================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            int userId = GetUserId();

            var order = await _orderService.GetOrderByIdAsync(id, userId);

            if (order == null)
                return NotFound();

            return Ok(order);
        }
        // =========================================
        // 🔐 LẤY USER ID TỪ JWT TOKEN
        // =========================================
        private int GetUserId()
        {
            var claim = User.FindFirst("id")
                        ?? User.FindFirst("UserId")
                        ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null && int.TryParse(claim.Value, out int userId))
                return userId;

            throw new Exception("Không thể xác thực người dùng");
        }
    

    // DELETE: api/order/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            try
            {
                int userId = GetUserId();

                var result = await _orderService.CancelOrderAsync(id, userId);

                if (!result)
                    return BadRequest(new { message = "Không thể hủy đơn" });

                return Ok(new { success = true, message = "Hủy đơn thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            try
            {
                var result = await _orderService.UpdateOrderStatusAsync(id, dto.Status);

                return Ok(new
                {
                    message = "Update status successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [HttpGet("admin/all")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllAsync();
            return Ok(orders);
        }
    } 
}