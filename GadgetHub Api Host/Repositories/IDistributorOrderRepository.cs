using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for distributor order data access.
    /// </summary>
    public interface IDistributorOrderRepository
    {
        Task<IEnumerable<DistributorOrder>> GetAllAsync();
        Task<DistributorOrder> GetByIdAsync(int id);
        Task AddAsync(DistributorOrder order);
        Task UpdateStatusAsync(int distributorOrderId, string status, string distributorOrderRef = null);
        Task<IEnumerable<DistributorOrder>> GetByDistributorIdAsync(int distributorId);
    }
}