using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of quotation data access.
    /// </summary>
    public class QuotationRepository : IQuotationRepository
    {
        private readonly GadgetHubDbContext _context;

        public QuotationRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Quotation>> GetAllAsync()
        {
            return await _context.Quotations.ToListAsync();
        }

        public async Task<Quotation> GetByIdAsync(int id)
        {
            return await _context.Quotations.FindAsync(id);
        }

        public async Task AddAsync(Quotation quotation)
        {
            await _context.Quotations.AddAsync(quotation);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Quotation>> GetByRequestIdAsync(int requestId)
        {
            return await _context.Quotations.Where(q => q.RequestID == requestId).ToListAsync();
        }

        public async Task<IEnumerable<Quotation>> GetByDistributorIdAsync(int distributorId)
        {
            return await _context.Quotations
                .Where(q => q.DistributorID == distributorId)
                .ToListAsync();
        }
    }
}