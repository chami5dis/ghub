using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for notification business logic.
    /// </summary>
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetByCustomerIdAsync(int customerId);
        Task AddAsync(CreateNotificationDto notificationDto);
        Task MarkAsReadAsync(int notificationId);
    }
}