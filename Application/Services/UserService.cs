using Application.IServices;
using Domain.Entities;
using Infrastructure.Cloudinaries;
using Infrastructure.IRepositories;
using Infrastructure.Repositories;
using Application.Common.DTOs;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        public UserService(IUserRepository userRepo, IConfiguration config, IEmailService emailService,ICloudinaryService cloudinaryService)
        {
            _userRepo = userRepo;
            _config = config;
            _emailService = emailService;
            _cloudinaryService = cloudinaryService;
        }

        private static Dictionary<string, (string Otp, DateTime Expiry)> _otpStore
       = new();

        public async Task<User> LoginAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);

            if (user == null)
                throw new Exception("Tài khoản không tồn tại");

            if (!user.Status)
                throw new Exception("Tài khoản bị khóa");

            if (user.AuthProvider == "Google")
                throw new Exception("Tài khoản này đăng nhập bằng Google");

            if (user.Password != password)
                throw new Exception("Sai mật khẩu");

            return user;
        }

        public async Task ForgotPasswordAsync(string username)
        {
            var user = await _userRepo.GetByUsernameAsync(username);

            if (user == null)
                throw new Exception("Username không tồn tại");
        }       

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existedUser = await _userRepo.GetByUsernameAsync(dto.Username);
            if (existedUser != null)
                throw new Exception("Username đã tồn tại");

            if (dto.Password.Length < 6)
                throw new Exception("Mật khẩu phải >= 6 ký tự");

            if (string.IsNullOrWhiteSpace(dto.Username))
                throw new Exception("Username không được để trống");

            var existedEmail = await _userRepo.GetByEmailAsync(dto.Email);
            if (existedEmail != null)
                throw new Exception("Email đã được sử dụng");

            var user = new User
            {
                Username = dto.Username.Trim(),
                Password = dto.Password, // ❌ plain text
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Status = true,
                Wallet = 0
            };

            await _userRepo.AddUserWithRoleAsync(user, "Customer");
        }

        public async Task<User> GetProfileAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("Không tìm thấy user");

            return user;
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _userRepo.GetByIdAsync(userId);
        }

        // =========================
        // LOAD NAME CHO CHECKOUT
        // =========================

        public async Task<string?> GetUserNameAsync(int userId)
        {
            return await _userRepo.GetUserNameByIdAsync(userId);
        }

        public async Task<List<StaffDto>> GetStaffsAsync()
        {
            var users = await _userRepo.GetUsersByRoleAsync("STAFF");

            return users.Select(u => new StaffDto
            {
                UserId = u.UserId,
                Username = u.Username,
                Name = u.Name,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Avatar = u.Avatar,
                Status = u.Status
            }).ToList();
        }

        public async Task CreateStaffAsync(StaffDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new Exception("Password không được để trống");
            var user = new User
            {
                Username = dto.Username,
                Password = dto.Password,
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Status = dto.Status
            };

            if (dto.AvatarFile != null)
            {
                var url = await _cloudinaryService.UploadAsync(dto.AvatarFile);
                user.Avatar = url;
            }

            await _userRepo.AddUserWithRoleAsync(user, "STAFF");
        }

        public async Task UpdateStaffAsync(int userId, StaffDto dto)
        {
            var existingUser = await _userRepo.GetByIdAsync(userId);

            if (existingUser == null)
                throw new Exception("Staff không tồn tại.");

            existingUser.Name = dto.Name;
            existingUser.Email = dto.Email;
            existingUser.PhoneNumber = dto.PhoneNumber;
            existingUser.Status = dto.Status;
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                existingUser.Password = dto.Password;
            }

            // Avatar
            if (dto.AvatarFile != null)
            {
                var url = await _cloudinaryService.UploadAsync(dto.AvatarFile);
                existingUser.Avatar = url;
            }

            await _userRepo.UpdateAsync(existingUser);
        }

        public async Task DeleteStaffAsync(int id)
        {
            var result = await _userRepo.DeleteAsync(id);
            if (!result)
                throw new Exception("Không tồn tại");
        }
        public async Task UpdateProfileAsync(UpdateProfileDto dto)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId);

            if (user == null)
                throw new Exception("Không tìm thấy user");

            // check email trùng nếu đổi email
            if (!string.IsNullOrWhiteSpace(dto.Email) &&
                dto.Email != user.Email)
            {
                var existed = await _userRepo.GetByEmailAsync(dto.Email);
                if (existed != null && existed.UserId != dto.UserId)
                    throw new Exception("Email đã được sử dụng");
            }

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;
            //user.Avatar = dto.Avatar;

            await _userRepo.UpdateAsync(user);
        }
        public async Task UpdateAvatarAsync(int userId, string avatarUrl)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("Không tìm thấy user");

            user.Avatar = avatarUrl;

            await _userRepo.UpdateAsync(user);
        }

        public async Task<User> GoogleLoginAsync(string idToken)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _config["Authentication:Google:ClientId"] }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

            var email = payload.Email;

            var user = await _userRepo.GetByEmailAsync(email);

            if (user == null)
            {
                user = new User
                {
                    Username = "google_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                    Email = email,
                    Name = payload.Name,
                    Avatar = payload.Picture,
                    PhoneNumber = "",
                    RoleId = "Customer",
                    AuthProvider = "Google",
                    Password = null,
                    Status = true,
                    Wallet = 0
                };

                await _userRepo.AddUserWithRoleAsync(user, "Customer");
            }

            return user;
        }

        // =========================
        // FORGOT PASSWORD
        // =========================
        public async Task SendOtpForgotPasswordAsync(string username)
        {
            var user = await _userRepo.GetByUsernameAsync(username);

            if (user == null)
                throw new Exception("Username không tồn tại");

            if (user.AuthProvider == "Google")
                throw new Exception("Tài khoản đăng nhập bằng Google không thể đổi mật khẩu");

            var otp = new Random().Next(100000, 999999).ToString();

            _otpStore[username] = (otp, DateTime.Now.AddMinutes(5));

            await _emailService.SendOtpAsync(user.Email, otp);
        }

        public async Task ResetPasswordWithOtpAsync(string username, string otp, string newPassword)
        {
            if (!_otpStore.ContainsKey(username))
                throw new Exception("OTP chưa được tạo");

            var stored = _otpStore[username];

            if (stored.Otp != otp)
                throw new Exception("OTP không đúng");

            if (stored.Expiry < DateTime.Now)
                throw new Exception("OTP đã hết hạn");

            var user = await _userRepo.GetByUsernameAsync(username);

            user.Password = newPassword;

            await _userRepo.UpdateAsync(user);

            _otpStore.Remove(username);
        }
    }
}