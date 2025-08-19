using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for customer business logic.
    /// </summary>
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
        Task<CustomerDto> GetCustomerByIdAsync(int id);
        Task AddCustomerAsync(CreateCustomerDto customerDto);
        Task UpdateCustomerAsync(int id, UpdateCustomerDto customerDto);
        Task DeleteCustomerAsync(int id);
    }
}