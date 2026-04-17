using Application.Common.DTOs;
using Application.IServices;
using Infrastructure.Cloudinaries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LTShop232.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ICloudinaryService _cloudinaryService;

        public UserController(
            IUserService userService,
            ICloudinaryService cloudinaryService)
        {
            _userService = userService;
            _cloudinaryService = cloudinaryService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            try
            {
                var user = await _userService.GetProfileAsync(id);

                return Ok(new
                {
                    user.UserId,
                    user.Username,
                    user.Name,
                    user.Email,
                    user.PhoneNumber,
                    user.Avatar,
                    user.RoleId,
                    user.CreateAt
                });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _userService.UpdateProfileAsync(dto);
                return Ok(new { message = "Cập nhật thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("upload-avatar/{userId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAvatar(int userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File không hợp lệ" });

            var imageUrl = await _cloudinaryService.UploadAsync(file, "lts232/avatars");

            if (string.IsNullOrEmpty(imageUrl))
                return StatusCode(500, new { message = "Upload thất bại" });

            await _userService.UpdateAvatarAsync(userId, imageUrl);

            return Ok(new { imageUrl });
        }
    }
}
