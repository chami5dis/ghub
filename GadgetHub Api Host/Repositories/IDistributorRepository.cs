using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for distributor data access.
    /// </summary>
    public interface IDistributorRepository
    {
        Task<IEnumerable<Distributor>> GetAllAsync();
        Task<Distributor> GetByIdAsync(int id);
        Task<Distributor> GetByUsernameAsync(string username);
        Task AddAsync(Distributor distributor);
        Task UpdateAsync(Distributor distributor);
        Task DeleteAsync(int id);
    }
}