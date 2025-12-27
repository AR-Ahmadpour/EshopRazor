using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using EshopRazor.Infrastructure;
using System;
using Microsoft.EntityFrameworkCore;


namespace EshopRazor.Application.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly ApplicationDbContext _context;

        public AddressRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Address>> GetUserAddressesAsync(int userId)
        {
            return await _context.Addresses
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task<Address?> GetByIdAsync(int id, int userId)
        {
            return await _context.Addresses
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        }

        public async Task AddAsync(Address address)
        {
            _context.Add(address);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Address address)
        {
            _context.Update(address);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Address address)
        {
            _context.Remove(address);
            await _context.SaveChangesAsync();
        }
    }
}
