using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of administrator business logic.
    /// </summary>
    public class AdministratorService : IAdministratorService
    {
        private readonly IAdministratorRepository _repository;

        public AdministratorService(IAdministratorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AdministratorDto>> GetAllAdministratorsAsync()
        {
            var admins = await _repository.GetAllAsync();
            var dtos = new List<AdministratorDto>();
            foreach (var a in admins)
            {
                dtos.Add(new AdministratorDto
                {
                    AdminID = a.AdminID,
                    Username = a.Username,
                    FullName = a.FullName,
                    ContactNumber = a.ContactNumber,
                    Email = a.Email
                });
            }
            return dtos;
        }

        public async Task<AdministratorDto> GetAdministratorByIdAsync(int id)
        {
            var a = await _repository.GetByIdAsync(id);
            if (a == null) return null;
            return new AdministratorDto
            {
                AdminID = a.AdminID,
                Username = a.Username,
                FullName = a.FullName,
                ContactNumber = a.ContactNumber,
                Email = a.Email
            };
        }

        public async Task AddAdministratorAsync(CreateAdministratorDto adminDto)
        {
            var existing = await _repository.GetByUsernameAsync(adminDto.Username);
            if (existing != null)
                throw new Exception("Username already exists. Please choose another.");

            var admin = new Administrator
            {
                Username = adminDto.Username,
                PasswordHash = PasswordHelper.HashPassword(adminDto.Password),
                FullName = adminDto.FullName,
                ContactNumber = adminDto.ContactNumber,
                Email = adminDto.Email
            };
            await _repository.AddAsync(admin);
        }

        public async Task UpdateAdministratorAsync(int id, UpdateAdministratorDto administratorDto)
        {
            var admin = new Administrator
            {
                AdminID = id,
                FullName = administratorDto.FullName,
                ContactNumber = administratorDto.ContactNumber,
                Email = administratorDto.Email
            };
            await _repository.UpdateAsync(admin);
        }

        public async Task DeleteAdministratorAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}