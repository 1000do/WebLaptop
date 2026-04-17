using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LTShop232.API.Controllers
{
[Authorize]
[ApiController]
[Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        // =============================
        // LẤY DANH SÁCH ADDRESS CỦA USER ĐANG LOGIN
        // =============================
        [HttpGet("my-addresses")]
        public async Task<IActionResult> GetMyAddresses()
        {
            int userId = GetUserId();

            var addresses = await _addressService.GetByUserAsync(userId);

            return Ok(addresses.Select(a => new
            {
                addressId = a.AddressId,
                detailAddress = a.DetailAddress
            }));
        }

        // =============================
        // TẠO ADDRESS
        // =============================
        [HttpPost]
        public async Task<IActionResult> Create(AddressCreateDto dto)
        {
            int userId = GetUserId();
            dto.UserId = userId;

            await _addressService.CreateAsync(dto);

            return Ok(new { message = "Tạo address thành công" });
        }

        // =============================
        // LẤY 1 ADDRESS
        // =============================
        [HttpGet("{addressId}")]
        public async Task<IActionResult> GetOne(int addressId)
        {
            int userId = GetUserId();

            var address = await _addressService
                .GetByUserAndIdAsync(userId, addressId);

            return Ok(address);
        }

        // =============================
        // UPDATE
        // =============================
        [HttpPut]
        public async Task<IActionResult> Update(AddressUpdateDto dto)
        {
            int userId = GetUserId();

            var isValid = await _addressService
                .ValidateAddressAsync(userId, dto.AddressId);

            if (!isValid)
                return Unauthorized("Không có quyền sửa địa chỉ này");

            await _addressService.UpdateAsync(dto);

            return Ok(new { message = "Update thành công" });
        }

        // =============================
        // DELETE
        // =============================
        [HttpDelete("{addressId}")]
        public async Task<IActionResult> Delete(int addressId)
        {
            int userId = GetUserId();

            await _addressService.DeleteAsync(userId, addressId);

            return Ok(new { message = "Xóa thành công" });
        }

        // =============================
        // LẤY USER ID TỪ TOKEN
        // =============================
        private int GetUserId()
        {
            var claim = User.FindFirst("id")
                ?? User.FindFirst("UserId")
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null && int.TryParse(claim.Value, out int userId))
                return userId;

            throw new Exception("Không thể xác thực người dùng");
        }
    }
}