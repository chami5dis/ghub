using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of quotation request business logic.
    /// </summary>
    public class QuotationRequestService : IQuotationRequestService
    {
        private readonly IQuotationRequestRepository _repository;

        public QuotationRequestService(IQuotationRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<QuotationRequestDto>> GetAllAsync()
        {
            var requests = await _repository.GetAllAsync();
            var dtos = new List<QuotationRequestDto>();
            foreach (var r in requests)
            {
                dtos.Add(new QuotationRequestDto
                {
                    RequestID = r.RequestID,
                    OrderID = r.OrderID,
                    ProductID = r.ProductID,
                    NeededQuantity = r.NeededQuantity,
                    Status = r.Status
                });
            }
            return dtos;
        }

        public async Task<QuotationRequestDto> GetByIdAsync(int id)
        {
            var r = await _repository.GetByIdAsync(id);
            if (r == null) return null;
            return new QuotationRequestDto
            {
                RequestID = r.RequestID,
                OrderID = r.OrderID,
                ProductID = r.ProductID,
                NeededQuantity = r.NeededQuantity,
                Status = r.Status
            };
        }

        public async Task AddAsync(CreateQuotationRequestDto requestDto)
        {
            var req = new QuotationRequest
            {
                OrderID = requestDto.OrderID,
                ProductID = requestDto.ProductID,
                NeededQuantity = requestDto.NeededQuantity,
                Status = string.IsNullOrEmpty(requestDto.Status) ? "Pending" : requestDto.Status
            };
            await _repository.AddAsync(req);
        }

        public async Task UpdateStatusAsync(int requestId, string status)
        {
            await _repository.UpdateStatusAsync(requestId, status);
        }

        public async Task<IEnumerable<QuotationRequestDto>> GetByOrderIdAsync(int orderId)
        {
            var requests = await _repository.GetByOrderIdAsync(orderId);
            var dtos = new List<QuotationRequestDto>();
            foreach (var r in requests)
            {
                dtos.Add(new QuotationRequestDto
                {
                    RequestID = r.RequestID,
                    OrderID = r.OrderID,
                    ProductID = r.ProductID,
                    NeededQuantity = r.NeededQuantity,
                    Status = r.Status
                });
            }
            return dtos;
        }
    }
}