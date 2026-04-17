using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.DTOs;
using Application.IServices;
using Domain.Entities;
using Infrastructure.IRepositories;

namespace Application.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepo;

        public AddressService(IAddressRepository addressRepo)
        {
            _addressRepo = addressRepo;
        }

        public async Task CreateAsync(AddressCreateDto dto)
        {
            var address = new Address
            {
                DetailAddress = dto.DetailAddress
            };

            await _addressRepo.CreateAddressForUserAsync(address, dto.UserId);
        }

        public async Task<List<Address>> GetByUserAsync(int userId)
        {
            return await _addressRepo.GetAddressesByUserIdAsync(userId);
        }

        //public async Task<List<Address>> GetAddressesByUserIdAsync(int userId)
        //public async Task<Address> GetByUserAndIdAsync(int userId, int addressId)
        //{
        //    return await _addressRepo.GetAddressesByUserIdAsync(userId);
        //    var address = await _repo.GetAddressByIdAndUserIdAsync(addressId, userId);
        //    if (address == null)
        //        throw new Exception("Không tìm thấy address");

        //    return address;
        //}
        public async Task<Address> GetByUserAndIdAsync(int userId, int addressId)
        {
            var address = await _addressRepo
                .GetAddressByIdAndUserIdAsync(addressId, userId);

            if (address == null)
                throw new Exception("Không tìm thấy address");

            return address;
        }

        // =========================
        // CHECK ADDRESS CÓ THUỘC USER KHÔNG
        // =========================
        //public async Task UpdateAsync(AddressUpdateDto dto)
        //{
        //    var address = await _repo.GetByIdAsync(dto.AddressId);
        //    if (address == null)
        //        throw new Exception("Không tìm thấy address");

        //    address.DetailAddress = dto.DetailAddress;

        //    await _repo.UpdateAsync(address);
        //}
        public async Task UpdateAsync(AddressUpdateDto dto)
        {
            var address = await _addressRepo.GetByIdAsync(dto.AddressId);

            if (address == null)
                throw new Exception("Không tìm thấy address");

            address.DetailAddress = dto.DetailAddress;

            await _addressRepo.UpdateAsync(address);
        }

        //public async Task<bool> ValidateAddressAsync(int userId, int addressId)
        //public async Task DeleteAsync(int addressId)
        //{
        //    return await _addressRepo.IsAddressBelongsToUserAsync(userId, addressId);
        //    await _repo.DeleteAsync(addressId);
        //}
        public async Task<bool> ValidateAddressAsync(int userId, int addressId)
        {
            return await _addressRepo
                .IsAddressBelongsToUserAsync(userId, addressId);
        }

        public async Task DeleteAsync(int userId, int addressId)
        {
            var isValid = await _addressRepo
                .IsAddressBelongsToUserAsync(userId, addressId);

            if (!isValid)
                throw new Exception("Không có quyền xóa địa chỉ này");

            await _addressRepo.RemoveAddressFromUserAsync(userId, addressId);

            await _addressRepo.DeleteAsync(addressId);
        }
    }
}