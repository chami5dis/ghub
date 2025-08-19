using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for quotation data access.
    /// </summary>
    public interface IQuotationRepository
    {
        Task<IEnumerable<Quotation>> GetAllAsync();
        Task<Quotation> GetByIdAsync(int id);
        Task AddAsync(Quotation quotation);
        Task<IEnumerable<Quotation>> GetByRequestIdAsync(int requestId);
        Task<IEnumerable<Quotation>> GetByDistributorIdAsync(int distributorId);
    }
}