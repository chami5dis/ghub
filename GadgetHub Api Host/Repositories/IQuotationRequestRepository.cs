using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for quotation request data access.
    /// </summary>
    public interface IQuotationRequestRepository
    {
        Task<IEnumerable<QuotationRequest>> GetAllAsync();
        Task<QuotationRequest> GetByIdAsync(int id);
        Task AddAsync(QuotationRequest request);
        Task UpdateStatusAsync(int requestId, string status);
        Task<IEnumerable<QuotationRequest>> GetByOrderIdAsync(int orderId);
    }
}