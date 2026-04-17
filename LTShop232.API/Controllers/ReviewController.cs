// vị trí LTShop232.API/Controllers/ReviewController
using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LTShop232.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _service;

        public ReviewController(IReviewService service)
        {
            _service = service;
        }

        // hàm helper lấy user id từ token
        private int GetUserId()
        {
            var claim = User.FindFirst("UserId") ?? User.FindFirst("id") ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null && int.TryParse(claim.Value, out int userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("Không thể xác thực danh tính người dùng");
        }


        // Get: 
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetReviewsByProductId(int productId)
        {
            var reviews = await _service.GetReviewsByProductIdAsync(productId);
            return Ok(reviews);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReviewCreateDto dto)
        {
            try
            {
                int userId = GetUserId();
                await _service.CreateReviewAsync(userId, dto);
                return Ok(new { message = "Đã thêm đánh giá" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReviewUpdateDto dto)
        {
            try
            {
                if (id != dto.ReviewId)
                    return BadRequest(new { message = "ID đánh giá không khớp" });

                int userId = GetUserId();
                dto.ReviewId = id;
                await _service.UpdateReviewAsync(userId, dto);
                return Ok(new { message = "Đã cập nhật đánh giá" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {

                int userId = GetUserId();
                await _service.DeleteReviewAsync(userId, id);
                return Ok(new { message = "Đã xóa đánh giá" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

}
