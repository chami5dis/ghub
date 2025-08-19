using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Data;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Implementation of notification data access.
    /// </summary>
    public class NotificationRepository : INotificationRepository
    {
        private readonly GadgetHubDbContext _context;

        public NotificationRepository(GadgetHubDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notification>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Notifications
                .Where(n => n.CustomerID == customerId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.ReadStatus = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}