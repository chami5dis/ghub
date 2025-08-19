using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for customer order data access.
    /// </summary>
    public interface ICustomerOrderRepository
    {
        Task<IEnumerable<CustomerOrder>> GetAllAsync();
        Task<CustomerOrder> GetByIdAsync(int id);
        Task AddAsync(CustomerOrder order, List<CustomerOrderItem> items);
        Task UpdateStatusAsync(int orderId, string status, System.DateTime? estimatedDeliveryDate = null);
        Task<IEnumerable<CustomerOrderItem>> GetOrderItemsAsync(int orderId);

        /// <summary>
        /// Gets all orders for a specific customer.
        /// </summary>
        Task<IEnumerable<CustomerOrder>> GetOrdersByCustomerIdAsync(int customerId);
    }
}