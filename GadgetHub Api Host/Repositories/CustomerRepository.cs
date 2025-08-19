using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of customer data access.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly GadgetHubDbContext _context;

        public CustomerRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<Customer> GetByUsernameAsync(string username)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Username == username);
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            var existing = await _context.Customers.FindAsync(customer.CustomerID);
            if (existing != null)
            {
                existing.FullName = customer.FullName;
                existing.Email = customer.Email;
                existing.Address = customer.Address;
                existing.ContactNumber = customer.ContactNumber;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }
    }
}