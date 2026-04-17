using Application.IServices;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LTShop232.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                throw new Exception("Không xác thực được người dùng");

            return int.Parse(claim.Value);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> Add(int productId)
        {
            await _wishlistService.AddAsync(GetUserId(), productId);
            return Ok("Added to wishlist");
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> Remove(int productId)
        {
            await _wishlistService.RemoveAsync(GetUserId(), productId);
            return Ok("Removed");
        }

        [HttpGet]
        public async Task<IActionResult> GetMyWishlist()
        {
            var result = await _wishlistService
                .GetMyWishlistAsync(GetUserId());

            return Ok(result);
        }
    }
}
