using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.IRepositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<Role?> GetRoleByNameAsync(string roleName);
        Task<string?> GetUserNameByIdAsync(int userId); // DÙNG CHO CHECKOUT

        Task AddUserWithRoleAsync(User user, string roleName);
        Task<User?> GetByIdAsync(int userId);
        Task UpdateAsync(User user);
        Task<List<User>> GetAllAsync();
        Task DeleteUserAsync(int userId);
        Task<bool> ExistsAsync(int userId);
        Task<IEnumerable<User>> GetUsersByRoleAsync(string roleName);
        Task<User> AddAsync(User user);
        Task<bool> DeleteAsync(int userId);
    }

}
