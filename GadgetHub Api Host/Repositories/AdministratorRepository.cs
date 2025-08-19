using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of administrator data access.
    /// </summary>
    public class AdministratorRepository : IAdministratorRepository
    {
        private readonly GadgetHubDbContext _context;

        public AdministratorRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Administrator>> GetAllAsync()
        {
            return await _context.Administrators.ToListAsync();
        }

        public async Task<Administrator> GetByIdAsync(int id)
        {
            return await _context.Administrators.FindAsync(id);
        }

        public async Task<Administrator> GetByUsernameAsync(string username)
        {
            return await _context.Administrators.FirstOrDefaultAsync(a => a.Username == username);
        }

        public async Task AddAsync(Administrator administrator)
        {
            await _context.Administrators.AddAsync(administrator);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Administrator administrator)
        {
            var existing = await _context.Administrators.FindAsync(administrator.AdminID);
            if (existing != null)
            {
                existing.FullName = administrator.FullName;
                existing.ContactNumber = administrator.ContactNumber;
                existing.Email = administrator.Email;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var administrator = await _context.Administrators.FindAsync(id);
            if (administrator != null)
            {
                _context.Administrators.Remove(administrator);
                await _context.SaveChangesAsync();
            }
        }
    }
}