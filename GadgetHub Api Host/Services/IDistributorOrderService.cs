using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for distributor order business logic.
    /// </summary>
    public interface IDistributorOrderService
    {
        Task<IEnumerable<DistributorOrderDto>> GetAllAsync();
        Task<DistributorOrderDto> GetByIdAsync(int id);
        Task AddAsync(CreateDistributorOrderDto orderDto);
        Task UpdateStatusAsync(int distributorOrderId, string status, string distributorOrderRef = null);
        Task<IEnumerable<DistributorOrderDto>> GetByDistributorIdAsync(int distributorId);
    }
}