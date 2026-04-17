using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

[Route("api/admin/users")]
[ApiController]
public class AdminUserController : ControllerBase
{
    private readonly IUserService _userService;

    public AdminUserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _userService.GetStaffsAsync());
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] StaffDto dto)
    {
        await _userService.CreateStaffAsync(dto);
        return Ok("Created");
    }

    [HttpPost("update/{id}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(int id, [FromForm] StaffDto dto)
    {
        await _userService.UpdateStaffAsync(id, dto);
        return Ok("Updated");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var staff = await _userService.GetByIdAsync(id);

        if (staff == null)
            return NotFound();

        var dto = new StaffDto
        {
            UserId = staff.UserId,
            Username = staff.Username,
            Name = staff.Name,
            Email = staff.Email,
            PhoneNumber = staff.PhoneNumber,
            Status = staff.Status
        };

        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.DeleteStaffAsync(id);
        return Ok("Deleted");
    }
}