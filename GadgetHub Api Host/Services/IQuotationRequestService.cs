using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for quotation request business logic.
    /// </summary>
    public interface IQuotationRequestService
    {
        Task<IEnumerable<QuotationRequestDto>> GetAllAsync();
        Task<QuotationRequestDto> GetByIdAsync(int id);
        Task AddAsync(CreateQuotationRequestDto requestDto);
        Task UpdateStatusAsync(int requestId, string status);
        Task<IEnumerable<QuotationRequestDto>> GetByOrderIdAsync(int orderId);
    }
}