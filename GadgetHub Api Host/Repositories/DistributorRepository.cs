using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of distributor data access.
    /// </summary>
    public class DistributorRepository : IDistributorRepository
    {
        private readonly GadgetHubDbContext _context;

        public DistributorRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Distributor>> GetAllAsync()
        {
            return await _context.Distributors.ToListAsync();
        }

        public async Task<Distributor> GetByIdAsync(int id)
        {
            return await _context.Distributors.FindAsync(id);
        }

        public async Task<Distributor> GetByUsernameAsync(string username)
        {
            return await _context.Distributors.FirstOrDefaultAsync(d => d.Username == username);
        }

        public async Task AddAsync(Distributor distributor)
        {
            await _context.Distributors.AddAsync(distributor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Distributor distributor)
        {
            var existing = await _context.Distributors.FindAsync(distributor.DistributorID);
            if (existing != null)
            {
                existing.CompanyName = distributor.CompanyName;
                existing.ContactNumber = distributor.ContactNumber;
                existing.Email = distributor.Email;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor != null)
            {
                _context.Distributors.Remove(distributor);
                await _context.SaveChangesAsync();
            }
        }
    }
}