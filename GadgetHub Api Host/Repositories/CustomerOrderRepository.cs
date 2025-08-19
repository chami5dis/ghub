using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of customer order data access.
    /// </summary>
    public class CustomerOrderRepository : ICustomerOrderRepository
    {
        private readonly GadgetHubDbContext _context;

        public CustomerOrderRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CustomerOrder>> GetAllAsync()
        {
            return await _context.CustomerOrders.ToListAsync();
        }

        public async Task<CustomerOrder> GetByIdAsync(int id)
        {
            return await _context.CustomerOrders.FindAsync(id);
        }

        public async Task AddAsync(CustomerOrder order, List<CustomerOrderItem> items)
        {
            await _context.CustomerOrders.AddAsync(order);
            await _context.SaveChangesAsync();

            foreach (var item in items)
            {
                item.OrderID = order.OrderID;
                await _context.CustomerOrderItems.AddAsync(item);
            }
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int orderId, string status, DateTime? estimatedDeliveryDate = null)
        {
            var order = await _context.CustomerOrders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                if (estimatedDeliveryDate.HasValue)
                    order.EstimatedDeliveryDate = estimatedDeliveryDate;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<CustomerOrderItem>> GetOrderItemsAsync(int orderId)
        {
            return await _context.CustomerOrderItems.Where(i => i.OrderID == orderId).ToListAsync();
        }

        public async Task<IEnumerable<CustomerOrder>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _context.CustomerOrders
                .Where(o => o.CustomerID == customerId)
                .ToListAsync();
        }
    }
}