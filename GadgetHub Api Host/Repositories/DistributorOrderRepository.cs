using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of distributor order data access.
    /// </summary>
    public class DistributorOrderRepository : IDistributorOrderRepository
    {
        private readonly GadgetHubDbContext _context;

        public DistributorOrderRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DistributorOrder>> GetAllAsync()
        {
            return await _context.DistributorOrders.ToListAsync();
        }

        public async Task<DistributorOrder> GetByIdAsync(int id)
        {
            return await _context.DistributorOrders.FindAsync(id);
        }

        public async Task AddAsync(DistributorOrder order)
        {
            await _context.DistributorOrders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int distributorOrderId, string status, string distributorOrderRef = null)
        {
            var order = await _context.DistributorOrders.FindAsync(distributorOrderId);
            if (order != null)
            {
                order.Status = status;
                if (!string.IsNullOrEmpty(distributorOrderRef))
                    order.DistributorOrderRef = distributorOrderRef;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<DistributorOrder>> GetByDistributorIdAsync(int distributorId)
        {
            return await _context.DistributorOrders.Where(o => o.DistributorID == distributorId).ToListAsync();
        }
    }
}