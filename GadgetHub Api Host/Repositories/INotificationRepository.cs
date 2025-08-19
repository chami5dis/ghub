using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for notification data access.
    /// </summary>
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetByCustomerIdAsync(int customerId);
        Task AddAsync(Notification notification);
        Task MarkAsReadAsync(int notificationId);
    }
}