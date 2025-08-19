using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of customer order business logic.
    /// </summary>
    public class CustomerOrderService : ICustomerOrderService
    {
        private readonly ICustomerOrderRepository _repository;

        public CustomerOrderService(ICustomerOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CustomerOrderDto>> GetAllOrdersAsync()
        {
            var orders = await _repository.GetAllAsync();
            var dtos = new List<CustomerOrderDto>();
            foreach (var o in orders)
            {
                dtos.Add(new CustomerOrderDto
                {
                    OrderID = o.OrderID,
                    CustomerID = o.CustomerID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    EstimatedDeliveryDate = o.EstimatedDeliveryDate,
                    OrderAddress = o.OrderAddress,
                    ContactNumber = o.ContactNumber
                });
            }
            return dtos;
        }

        public async Task<CustomerOrderDto> GetOrderByIdAsync(int id)
        {
            var o = await _repository.GetByIdAsync(id);
            if (o == null) return null;
            return new CustomerOrderDto
            {
                OrderID = o.OrderID,
                CustomerID = o.CustomerID,
                OrderDate = o.OrderDate,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                EstimatedDeliveryDate = o.EstimatedDeliveryDate,
                OrderAddress = o.OrderAddress,
                ContactNumber = o.ContactNumber
            };
        }

        public async Task AddOrderAsync(CreateCustomerOrderDto orderDto)
        {
            var order = new CustomerOrder
            {
                CustomerID = orderDto.CustomerID,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                TotalAmount = 0, // You can calculate this based on items
                OrderAddress = orderDto.OrderAddress,
                ContactNumber = orderDto.ContactNumber
            };

            var items = new List<CustomerOrderItem>();
            foreach (var itemDto in orderDto.Items)
            {
                items.Add(new CustomerOrderItem
                {
                    ProductID = itemDto.ProductID,
                    Quantity = itemDto.Quantity,
                    Price = itemDto.Price
                });
                order.TotalAmount += itemDto.Price * itemDto.Quantity;
            }

            await _repository.AddAsync(order, items);
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status, DateTime? estimatedDeliveryDate = null)
        {
            await _repository.UpdateStatusAsync(orderId, status, estimatedDeliveryDate);
        }

        public async Task<IEnumerable<CustomerOrderItemDto>> GetOrderItemsAsync(int orderId)
        {
            var items = await _repository.GetOrderItemsAsync(orderId);
            var dtos = new List<CustomerOrderItemDto>();
            foreach (var i in items)
            {
                dtos.Add(new CustomerOrderItemDto
                {
                    OrderItemID = i.OrderItemID,
                    OrderID = i.OrderID,
                    ProductID = i.ProductID,
                    Quantity = i.Quantity,
                    Price = i.Price
                });
            }
            return dtos;
        }

        public async Task<IEnumerable<CustomerOrderDto>> GetOrdersByCustomerIdAsync(int customerId)
        {
            var orders = await _repository.GetOrdersByCustomerIdAsync(customerId);
            var dtos = new List<CustomerOrderDto>();
            foreach (var o in orders)
            {
                dtos.Add(new CustomerOrderDto
                {
                    OrderID = o.OrderID,
                    CustomerID = o.CustomerID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    EstimatedDeliveryDate = o.EstimatedDeliveryDate,
                    OrderAddress = o.OrderAddress,
                    ContactNumber = o.ContactNumber
                });
            }
            return dtos;
        }
    }
}