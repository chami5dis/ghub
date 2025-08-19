using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of distributor business logic.
    /// </summary>
    public class DistributorService : IDistributorService
    {
        private readonly IDistributorRepository _repository;

        public DistributorService(IDistributorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<DistributorDto>> GetAllDistributorsAsync()
        {
            var distributors = await _repository.GetAllAsync();
            var dtos = new List<DistributorDto>();
            foreach (var d in distributors)
            {
                dtos.Add(new DistributorDto
                {
                    DistributorID = d.DistributorID,
                    Username = d.Username,
                    CompanyName = d.CompanyName,
                    ContactNumber = d.ContactNumber,
                    Email = d.Email
                });
            }
            return dtos;
        }

        public async Task<DistributorDto> GetDistributorByIdAsync(int id)
        {
            var d = await _repository.GetByIdAsync(id);
            if (d == null) return null;
            return new DistributorDto
            {
                DistributorID = d.DistributorID,
                Username = d.Username,
                CompanyName = d.CompanyName,
                ContactNumber = d.ContactNumber,
                Email = d.Email
            };
        }

        public async Task AddDistributorAsync(CreateDistributorDto distributorDto)
        {
            var existing = await _repository.GetByUsernameAsync(distributorDto.Username);
            if (existing != null)
                throw new Exception("Username already exists. Please choose another.");

            var distributor = new Distributor
            {
                Username = distributorDto.Username,
                PasswordHash = PasswordHelper.HashPassword(distributorDto.Password),
                CompanyName = distributorDto.CompanyName,
                ContactNumber = distributorDto.ContactNumber,
                Email = distributorDto.Email
            };
            await _repository.AddAsync(distributor);
        }

        public async Task UpdateDistributorAsync(int id, UpdateDistributorDto distributorDto)
        {
            var distributor = new Distributor
            {
                DistributorID = id,
                CompanyName = distributorDto.CompanyName,
                ContactNumber = distributorDto.ContactNumber,
                Email = distributorDto.Email
            };
            await _repository.UpdateAsync(distributor);
        }

        public async Task DeleteDistributorAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}