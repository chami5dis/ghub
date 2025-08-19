using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Data
{
    /// <summary>
    /// Database context for GadgetHub.
    /// </summary>
    public class GadgetHubDbContext : DbContext
    {
        public GadgetHubDbContext(DbContextOptions<GadgetHubDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Administrator> Administrators { get; set; }
        public DbSet<Distributor> Distributors { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<CustomerOrder> CustomerOrders { get; set; }
        public DbSet<CustomerOrderItem> CustomerOrderItems { get; set; }
        public DbSet<QuotationRequest> QuotationRequests { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<DistributorOrder> DistributorOrders { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}