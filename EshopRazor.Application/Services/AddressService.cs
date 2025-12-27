using EshopRazor.Application.DTOs;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.Services
{

    public class AddressService
    {
        private readonly IAddressRepository _repository;

        public AddressService(IAddressRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AddressDto>> GetUserAddressesAsync(int userId)
        {
            var list = await _repository.GetUserAddressesAsync(userId);

            return list.Select(x => new AddressDto
            {
                Id = x.Id,
                Title = x.Title,
                Street = x.Street,
                City = x.City,
                PostalCode = x.PostalCode,
                Phone = x.Phone,
                IsDefault = x.IsDefault
            }).ToList();
        }

        public async Task<int> CreateAsync(int userId, CreateAddressRequest req)
        {
            var entity = new Address
            {
                UserId = userId,
                Title = req.Title,
                Street = req.Street,
                City = req.City,
                PostalCode = req.PostalCode,
                Phone = req.Phone,
                IsDefault = req.IsDefault
            };

            await _repository.AddAsync(entity);
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(int id, int userId, CreateAddressRequest req)
        {
            var entity = await _repository.GetByIdAsync(id, userId);
            if (entity == null) return false;

            entity.Title = req.Title;
            entity.Street = req.Street;
            entity.City = req.City;
            entity.PostalCode = req.PostalCode;
            entity.Phone = req.Phone;
            entity.IsDefault = req.IsDefault;

            await _repository.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var entity = await _repository.GetByIdAsync(id, userId);
            if (entity == null) return false;

            await _repository.DeleteAsync(entity);
            return true;
        }
    }
}