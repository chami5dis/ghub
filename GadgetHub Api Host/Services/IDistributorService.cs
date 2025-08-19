using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for distributor business logic.
    /// </summary>
    public interface IDistributorService
    {
        Task<IEnumerable<DistributorDto>> GetAllDistributorsAsync();
        Task<DistributorDto> GetDistributorByIdAsync(int id);
        Task AddDistributorAsync(CreateDistributorDto distributorDto);
        Task UpdateDistributorAsync(int id, UpdateDistributorDto distributorDto);
        Task DeleteDistributorAsync(int id);
    }
}