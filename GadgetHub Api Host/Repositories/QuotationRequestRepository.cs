using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of quotation request data access.
    /// </summary>
    public class QuotationRequestRepository : IQuotationRequestRepository
    {
        private readonly GadgetHubDbContext _context;

        public QuotationRequestRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<QuotationRequest>> GetAllAsync()
        {
            return await _context.QuotationRequests.ToListAsync();
        }

        public async Task<QuotationRequest> GetByIdAsync(int id)
        {
            return await _context.QuotationRequests.FindAsync(id);
        }

        public async Task AddAsync(QuotationRequest request)
        {
            await _context.QuotationRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int requestId, string status)
        {
            var req = await _context.QuotationRequests.FindAsync(requestId);
            if (req != null)
            {
                req.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<QuotationRequest>> GetByOrderIdAsync(int orderId)
        {
            return await _context.QuotationRequests.Where(q => q.OrderID == orderId).ToListAsync();
        }
    }
}