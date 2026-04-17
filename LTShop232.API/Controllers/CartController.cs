using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LTShop232.API.Controllers
{
    [Authorize] // bắt buộc
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        // Get : api/my-cart
        [HttpGet("my-cart")]
        public async Task<IActionResult> GetMyCart()
        {
            int userId = GetUserId();
            var cartDto = await _service.GetCartAsync(userId);
            return Ok(cartDto);

        }

        [HttpPost("sync")]
        public async Task<IActionResult> SyncCart([FromBody] List<AddToCartDto> guestItem)
        {
            try
            {
                int userId = GetUserId();
                foreach (var item in guestItem)
                {
                    await _service.AddToCartAsync(userId, item);
                }

                return Ok("Đồng bộ giỏ hàng hoàn tất");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // POST: api/cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            try
            {
                int userId = GetUserId();
                await _service.AddToCartAsync(userId, dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        // PUT: api/cart/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            try
            {
                int userId = GetUserId(); //hardcode tạm thời
                await _service.UpdateQuantityAsync(userId, productId, quantity);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/cart/remove/{productId}
        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> RemoveItem(int productId)
        {
            int userId = GetUserId(); //hardcode tạm thời
            await _service.RemoveItemAsync(userId, productId);
            return Ok();
        }




        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            int userId = GetUserId();
            var itemCount = await _service.GetCartCountAsync(userId);
            return Ok(new { itemCount });
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            int userId = GetUserId();
            await _service.ClearCartAsync(userId);
            return Ok(new { message = "Cart cleared" });
        }


        private int GetUserId()
        {
            var userIdClaim = User.FindFirst("id") ?? User.FindFirst("UserId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId; // id thật của người dùng
            }
            throw new Exception("Không thể xác thực danh tính người dùng");
        }
    }
}
