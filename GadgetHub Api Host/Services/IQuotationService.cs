using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for quotation business logic.
    /// </summary>
    public interface IQuotationService
    {
        Task<IEnumerable<QuotationDto>> GetAllAsync();
        Task<QuotationDto> GetByIdAsync(int id);
        Task AddAsync(CreateQuotationDto quotationDto);
        Task<IEnumerable<QuotationDto>> GetByRequestIdAsync(int requestId);
        Task<IEnumerable<QuotationDto>> GetByDistributorIdAsync(int distributorId);
    }
}