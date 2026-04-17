using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LTShop232Context _context;

        public UserRepository(LTShop232Context context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Rolename == roleName);
        }

        public async Task AddUserWithRoleAsync(User user, string roleName)
        {
            if (user.Status == null)
                user.Status = true;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Lấy role theo tên
                var role = await GetRoleByNameAsync(roleName);
                if (role == null)
                    throw new Exception($"Role '{roleName}' không tồn tại trong bảng Roles.");

                // Gán roleId cho user
                user.RoleId = role.RoleId;
                user.CreateAt = DateTime.Now;

                // Thêm user
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<string?> GetUserNameByIdAsync(int userId)
        {
            return await _context.Users
                                 .Where(u => u.UserId == userId)
                                 .Select(u => u.Name)
                                 .FirstOrDefaultAsync();
        }


        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                                 .Include(u => u.Role)
                                 .ToListAsync();
        }
        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("Không tìm thấy người dùng cần xóa.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(int userId)
        {
            return await _context.Users.AnyAsync(u => u.UserId == userId);
        }
        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string roleName)
        {
            return await _context.Users
                                 .Include(u => u.Role)
                                 .Where(u => u.Role.Rolename == roleName)
                                 .ToListAsync();
        }

        public async Task<User> AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
