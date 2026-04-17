using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.IRepositories
{
    public interface IAddressRepository
    {
        // ========================
        // CRUD ADDRESS
        // ========================
        Task<List<Address>> GetAllAsync();
        Task<Address?> GetByIdAsync(int id);
        Task CreateAsync(Address address);
        Task UpdateAsync(Address address);
        Task DeleteAsync(int id);

        // ========================
        // ADDRESS THEO USER
        // ========================

        // Lấy toàn bộ địa chỉ của 1 User (để select ở checkout)
        Task<List<Address>> GetAddressesByUserIdAsync(int userId);

        // Lấy 1 địa chỉ theo AddressId + UserId (validate bảo mật)
        Task<Address?> GetAddressByIdAndUserIdAsync(int addressId, int userId);

        // Tạo địa chỉ và gắn với User
        Task CreateAddressForUserAsync(Address address, int userId);

        // Xoá liên kết UserAddress (không xoá Address gốc nếu muốn)
        Task RemoveAddressFromUserAsync(int userId, int addressId);

        // Kiểm tra Address có thuộc User không (khi tạo Order)
        Task<bool> IsAddressBelongsToUserAsync(int userId, int addressId);
    }
}