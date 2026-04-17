using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.IServices
{
    public interface IAddressService
    {
        Task CreateAsync(AddressCreateDto dto);

        Task<List<Address>> GetByUserAsync(int userId);

        Task<Address> GetByUserAndIdAsync(int userId, int addressId);

        Task UpdateAsync(AddressUpdateDto dto);

        Task DeleteAsync(int userId, int addressId);

        Task<bool> ValidateAddressAsync(int userId, int addressId);
    }
}
