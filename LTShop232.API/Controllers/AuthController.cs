using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IJwtService _jwtService;

    public AuthController(IUserService userService, IJwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userService.LoginAsync(dto.Username, dto.Password);

        var token = _jwtService.GenerateToken(user);

        return Ok(new
        {
            token,
            userId = user.UserId,
            username = user.Username,
            roleId = user.RoleId
        });
    }

    // 🔥 API lấy fullname của user đang login
    [Authorize]
    [HttpGet("me/fullname")]
    public async Task<IActionResult> GetMyFullName()
    {
        int userId = GetUserId();

        var fullName = await _userService.GetUserNameAsync(userId);

        if (fullName == null)
            return NotFound("Không tìm thấy người dùng");

        return Ok(new
        {
            userId,
            fullName
        });
    }

    private int GetUserId()
    {
        var claim = User.FindFirst("id")
                 ?? User.FindFirst("UserId")
                 ?? User.FindFirst(ClaimTypes.NameIdentifier);

        if (claim != null && int.TryParse(claim.Value, out int userId))
            return userId;

        throw new Exception("Không thể xác thực người dùng");
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        try
        {
            await _userService.SendOtpForgotPasswordAsync(dto.Username);
            return Ok(new { message = "Username hợp lệ. Bạn có thể đặt lại mật khẩu." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordOtpDto dto)
    {
        try
        {
            await _userService.ResetPasswordWithOtpAsync(
                dto.Username,
                dto.Otp,
                dto.NewPassword
            );

            return Ok(new { message = "Đổi mật khẩu thành công." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            await _userService.RegisterAsync(dto);
            return Ok(new { message = "Đăng ký thành công" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin(GoogleLoginRequest request)
    {
        var user = await _userService.GoogleLoginAsync(request.IdToken);

        var token = _jwtService.GenerateToken(user);

        return Ok(new
        {
            token,
            userId = user.UserId,
            username = user.Username,
            roleId = user.RoleId
        });
    }
}
