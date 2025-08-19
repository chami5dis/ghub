using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of customer business logic.
    /// </summary>
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _repository.GetAllAsync();
            var dtos = new List<CustomerDto>();
            foreach (var c in customers)
            {
                dtos.Add(new CustomerDto
                {
                    CustomerID = c.CustomerID,
                    Username = c.Username,
                    FullName = c.FullName,
                    Email = c.Email,
                    Address = c.Address,
                    ContactNumber = c.ContactNumber
                });
            }
            return dtos;
        }

        public async Task<CustomerDto> GetCustomerByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null) return null;
            return new CustomerDto
            {
                CustomerID = c.CustomerID,
                Username = c.Username,
                FullName = c.FullName,
                Email = c.Email,
                Address = c.Address,
                ContactNumber = c.ContactNumber
            };
        }

        public async Task AddCustomerAsync(CreateCustomerDto customerDto)
        {
            var existing = await _repository.GetByUsernameAsync(customerDto.Username);
            if (existing != null)
                throw new Exception("Username already exists. Please choose another.");

            var customer = new Customer
            {
                Username = customerDto.Username,
                PasswordHash = PasswordHelper.HashPassword(customerDto.Password),
                FullName = customerDto.FullName,
                Email = customerDto.Email,
                Address = customerDto.Address,
                ContactNumber = customerDto.ContactNumber
            };
            await _repository.AddAsync(customer);
        }

        public async Task UpdateCustomerAsync(int id, UpdateCustomerDto customerDto)
        {
            var customer = new Customer
            {
                CustomerID = id,
                FullName = customerDto.FullName,
                Email = customerDto.Email,
                Address = customerDto.Address,
                ContactNumber = customerDto.ContactNumber
            };
            await _repository.UpdateAsync(customer);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}