using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;


namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for product data access.
    /// </summary>
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
