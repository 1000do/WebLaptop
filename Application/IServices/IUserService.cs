using Domain.Entities;

namespace Application.IServices
{
    public interface IUserService
    {
        Task<User> LoginAsync(string username, string password);
        Task<string?> GetUserNameAsync(int userId); // dùng cho checkout
        Task<User?> GetByIdAsync(int userId);

        Task ForgotPasswordAsync(string username);
        Task RegisterAsync(RegisterDto dto);
        Task UpdateProfileAsync(UpdateProfileDto dto);
        Task<User> GetProfileAsync(int userId);
        Task UpdateAvatarAsync(int userId, string avatarUrl);
        Task<User> GoogleLoginAsync(string idToken);
        Task SendOtpForgotPasswordAsync(string username);
        Task ResetPasswordWithOtpAsync(string username, string otp, string newPassword);
        Task<List<StaffDto>> GetStaffsAsync();
        Task CreateStaffAsync(StaffDto dto);
        Task UpdateStaffAsync(int id, StaffDto dto);
        Task DeleteStaffAsync(int id);
    }
}
