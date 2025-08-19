using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of notification business logic.
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repository;

        public NotificationService(INotificationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<NotificationDto>> GetByCustomerIdAsync(int customerId)
        {
            var notifications = await _repository.GetByCustomerIdAsync(customerId);
            var dtos = new List<NotificationDto>();
            foreach (var n in notifications)
            {
                dtos.Add(new NotificationDto
                {
                    NotificationID = n.NotificationID,
                    CustomerID = n.CustomerID,
                    Message = n.Message,
                    ReadStatus = n.ReadStatus,
                    CreatedAt = n.CreatedAt
                });
            }
            return dtos;
        }

        public async Task AddAsync(CreateNotificationDto notificationDto)
        {
            var notification = new Notification
            {
                CustomerID = notificationDto.CustomerID,
                Message = notificationDto.Message,
                ReadStatus = false,
                CreatedAt = DateTime.UtcNow
            };
            await _repository.AddAsync(notification);
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            await _repository.MarkAsReadAsync(notificationId);
        }
    }
}