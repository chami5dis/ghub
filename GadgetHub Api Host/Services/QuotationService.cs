using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of quotation business logic.
    /// </summary>
    public class QuotationService : IQuotationService
    {
        private readonly IQuotationRepository _repository;

        public QuotationService(IQuotationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<QuotationDto>> GetAllAsync()
        {
            var quotations = await _repository.GetAllAsync();
            var dtos = new List<QuotationDto>();
            foreach (var q in quotations)
            {
                dtos.Add(new QuotationDto
                {
                    QuotationID = q.QuotationID,
                    RequestID = q.RequestID,
                    DistributorID = q.DistributorID,
                    QuotationDate = q.QuotationDate,
                    PricePerUnit = q.PricePerUnit,
                    QuantityAvailable = q.QuantityAvailable,
                    EstimatedDeliveryDays = q.EstimatedDeliveryDays
                });
            }
            return dtos;
        }

        public async Task<QuotationDto> GetByIdAsync(int id)
        {
            var q = await _repository.GetByIdAsync(id);
            if (q == null) return null;
            return new QuotationDto
            {
                QuotationID = q.QuotationID,
                RequestID = q.RequestID,
                DistributorID = q.DistributorID,
                QuotationDate = q.QuotationDate,
                PricePerUnit = q.PricePerUnit,
                QuantityAvailable = q.QuantityAvailable,
                EstimatedDeliveryDays = q.EstimatedDeliveryDays
            };
        }

        public async Task AddAsync(CreateQuotationDto quotationDto)
        {
            var quotation = new Quotation
            {
                RequestID = quotationDto.RequestID,
                DistributorID = quotationDto.DistributorID,
                QuotationDate = DateTime.UtcNow,
                PricePerUnit = quotationDto.PricePerUnit,
                QuantityAvailable = quotationDto.QuantityAvailable,
                EstimatedDeliveryDays = quotationDto.EstimatedDeliveryDays
            };
            await _repository.AddAsync(quotation);
        }

        public async Task<IEnumerable<QuotationDto>> GetByRequestIdAsync(int requestId)
        {
            var quotations = await _repository.GetByRequestIdAsync(requestId);
            var dtos = new List<QuotationDto>();
            foreach (var q in quotations)
            {
                dtos.Add(new QuotationDto
                {
                    QuotationID = q.QuotationID,
                    RequestID = q.RequestID,
                    DistributorID = q.DistributorID,
                    QuotationDate = q.QuotationDate,
                    PricePerUnit = q.PricePerUnit,
                    QuantityAvailable = q.QuantityAvailable,
                    EstimatedDeliveryDays = q.EstimatedDeliveryDays
                });
            }
            return dtos;
        }

        public async Task<IEnumerable<QuotationDto>> GetByDistributorIdAsync(int distributorId)
        {
            var quotations = await _repository.GetByDistributorIdAsync(distributorId);
            var dtos = new List<QuotationDto>();
            foreach (var q in quotations)
            {
                dtos.Add(new QuotationDto
                {
                    QuotationID = q.QuotationID,
                    RequestID = q.RequestID,
                    DistributorID = q.DistributorID,
                    QuotationDate = q.QuotationDate,
                    PricePerUnit = q.PricePerUnit,
                    QuantityAvailable = q.QuantityAvailable,
                    EstimatedDeliveryDays = q.EstimatedDeliveryDays
                });
            }
            return dtos;
        }
    }
}