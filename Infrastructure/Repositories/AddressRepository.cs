using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly LTShop232Context _context;

        public AddressRepository(LTShop232Context context)
        {
            _context = context;
        }

        // ========================
        // CRUD ADDRESS
        // ========================

        public async Task<List<Address>> GetAllAsync()
        {
            return await _context.Addresses.ToListAsync();
        }

        public async Task<Address?> GetByIdAsync(int id)
        {
            return await _context.Addresses.FindAsync(id);
        }

        public async Task CreateAsync(Address address)
        {
            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Address address)
        {
            _context.Addresses.Update(address);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var address = await _context.Addresses.FindAsync(id);
            if (address != null)
            {
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
            }
        }

        // ========================
        // ADDRESS THEO USER
        // ========================

        public async Task<List<Address>> GetAddressesByUserIdAsync(int userId)
        {
            return await _context.UserAddresses
                                 .Where(ua => ua.UserId == userId)
                                 .Select(ua => ua.Address)
                                 .ToListAsync();
        }

        public async Task<Address?> GetAddressByIdAndUserIdAsync(int addressId, int userId)
        {
            return await _context.UserAddresses
                                 .Where(ua => ua.UserId == userId && ua.AddressId == addressId)
                                 .Select(ua => ua.Address)
                                 .FirstOrDefaultAsync();
        }



        public async Task CreateAddressForUserAsync(Address address, int userId)
        {
            _context.Addresses.Add(address);

            var userAddress = new UserAddress
            {
                UserId = userId,
                Address = address
            };

            _context.UserAddresses.Add(userAddress);

            await _context.SaveChangesAsync();
        }

        public async Task RemoveAddressFromUserAsync(int userId, int addressId)
        {
            var userAddress = await _context.UserAddresses
                                            .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AddressId == addressId);

            if (userAddress != null)
            {
                _context.UserAddresses.Remove(userAddress);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsAddressBelongsToUserAsync(int userId, int addressId)
        {
            return await _context.UserAddresses
                                 .AnyAsync(ua => ua.UserId == userId && ua.AddressId == addressId);
        }
    }
}