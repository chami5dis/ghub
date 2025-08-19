using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for administrator data access.
    /// </summary>
    public interface IAdministratorRepository
    {
        Task<IEnumerable<Administrator>> GetAllAsync();
        Task<Administrator> GetByIdAsync(int id);
        Task<Administrator> GetByUsernameAsync(string username);
        Task AddAsync(Administrator administrator);
        Task UpdateAsync(Administrator administrator);
        Task DeleteAsync(int id);
    }
}