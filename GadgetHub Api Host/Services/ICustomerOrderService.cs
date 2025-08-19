using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for customer order business logic.
    /// </summary>
    public interface ICustomerOrderService
    {
        Task<IEnumerable<CustomerOrderDto>> GetAllOrdersAsync();
        Task<CustomerOrderDto> GetOrderByIdAsync(int id);
        Task AddOrderAsync(CreateCustomerOrderDto orderDto);
        Task UpdateOrderStatusAsync(int orderId, string status, System.DateTime? estimatedDeliveryDate = null);
        Task<IEnumerable<CustomerOrderItemDto>> GetOrderItemsAsync(int orderId);

        /// <summary>
        /// Gets all orders for a specific customer.
        /// </summary>
        Task<IEnumerable<CustomerOrderDto>> GetOrdersByCustomerIdAsync(int customerId);
    }
}