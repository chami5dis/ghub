using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of distributor order business logic.
    /// </summary>
    public class DistributorOrderService : IDistributorOrderService
    {
        private readonly IDistributorOrderRepository _repository;

        public DistributorOrderService(IDistributorOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<DistributorOrderDto>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();
            var dtos = new List<DistributorOrderDto>();
            foreach (var o in orders)
            {
                dtos.Add(new DistributorOrderDto
                {
                    DistributorOrderID = o.DistributorOrderID,
                    QuotationID = o.QuotationID,
                    DistributorID = o.DistributorID,
                    ProductID = o.ProductID,
                    Quantity = o.Quantity,
                    CustomerOrderID = o.CustomerOrderID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    DistributorOrderRef = o.DistributorOrderRef
                });
            }
            return dtos;
        }

        public async Task<DistributorOrderDto> GetByIdAsync(int id)
        {
            var o = await _repository.GetByIdAsync(id);
            if (o == null) return null;
            return new DistributorOrderDto
            {
                DistributorOrderID = o.DistributorOrderID,
                QuotationID = o.QuotationID,
                DistributorID = o.DistributorID,
                ProductID = o.ProductID,
                Quantity = o.Quantity,
                CustomerOrderID = o.CustomerOrderID,
                OrderDate = o.OrderDate,
                Status = o.Status,
                DistributorOrderRef = o.DistributorOrderRef
            };
        }

        public async Task AddAsync(CreateDistributorOrderDto orderDto)
        {
            var order = new DistributorOrder
            {
                QuotationID = orderDto.QuotationID,
                DistributorID = orderDto.DistributorID,
                ProductID = orderDto.ProductID,
                Quantity = orderDto.Quantity,
                CustomerOrderID = orderDto.CustomerOrderID,
                OrderDate = orderDto.OrderDate,
                Status = orderDto.Status,
                DistributorOrderRef = orderDto.DistributorOrderRef
            };
            await _repository.AddAsync(order);
        }

        public async Task UpdateStatusAsync(int distributorOrderId, string status, string distributorOrderRef = null)
        {
            await _repository.UpdateStatusAsync(distributorOrderId, status, distributorOrderRef);
        }

        public async Task<IEnumerable<DistributorOrderDto>> GetByDistributorIdAsync(int distributorId)
        {
            var orders = await _repository.GetByDistributorIdAsync(distributorId);
            var dtos = new List<DistributorOrderDto>();
            foreach (var o in orders)
            {
                dtos.Add(new DistributorOrderDto
                {
                    DistributorOrderID = o.DistributorOrderID,
                    QuotationID = o.QuotationID,
                    DistributorID = o.DistributorID,
                    ProductID = o.ProductID,
                    Quantity = o.Quantity,
                    CustomerOrderID = o.CustomerOrderID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    DistributorOrderRef = o.DistributorOrderRef
                });
            }
            return dtos;
        }
    }
}