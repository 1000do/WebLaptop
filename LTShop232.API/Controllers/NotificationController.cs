using System.Security.Claims;
using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationsController(INotificationService service)
    {
        _service = service;
    }

    // 👑 ADMIN ONLY
    [Authorize(Roles = "ADMIN")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    // 👤 USER hoặc ADMIN đều được
    [Authorize(Roles = "ADMIN,USER")]
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        // Lấy userId từ token
        var claimUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (claimUserId == null)
            return Unauthorized();

        // Nếu là USER → chỉ được xem của chính mình
        if (User.IsInRole("USER") && claimUserId != userId.ToString())
            return Forbid();

        return Ok(await _service.GetByUserAsync(userId));
    }

    // 👑 ADMIN tạo notification
    [Authorize(Roles = "ADMIN")]
    [HttpPost]
    public async Task<IActionResult> Create(NotificationDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok();
    }

    // USER hoặc ADMIN được mark read (nhưng kiểm tra quyền trong service nếu muốn nâng cao)
    [Authorize(Roles = "ADMIN,USER")]
    [HttpPut("read/{id}")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await _service.MarkAsReadAsync(id);
        return NoContent();
    }

    // 👑 ADMIN delete
    [Authorize(Roles = "ADMIN,USER")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
    [Authorize(Roles = "ADMIN,USER")]
    [HttpGet("unread-count/{userId}")]
    public async Task<IActionResult> GetUnreadCount(int userId)
    {
        var claimUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (claimUserId == null)
            return Unauthorized();

        if (User.IsInRole("USER") && claimUserId != userId.ToString())
            return Forbid();

        var count = await _service.GetUnreadCountAsync(userId);
        return Ok(count);
    }
}