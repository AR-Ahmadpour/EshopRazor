using EshopRazor.Domain.Entities;
using System;


namespace EshopRazor.Application.Interfaces
{
    public interface IAddressRepository
    {
        Task<List<Address>> GetUserAddressesAsync(int userId);
        Task<Address?> GetByIdAsync(int id, int userId);
        Task AddAsync(Address address);
        Task UpdateAsync(Address address);
        Task DeleteAsync(Address address);
    }
}
