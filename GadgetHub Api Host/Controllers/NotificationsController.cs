using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing notifications.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationsController(INotificationService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all notifications for a customer. (Customer only)
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpGet("by-customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetByCustomerId(int customerId)
        {
            // Only allow the customer to view their own notifications
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            if (userId != customerId)
                return Forbid();

            var notifications = await _service.GetByCustomerIdAsync(customerId);
            return Ok(notifications);
        }

        /// <summary>
        /// Add a new notification. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CreateNotificationDto notificationDto)
        {
            await _service.AddAsync(notificationDto);
            return Ok(new { Message = "Notification sent." });
        }

        /// <summary>
        /// Mark a notification as read. (Customer only)
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpPut("{notificationId}/read")]
        public async Task<ActionResult> MarkAsRead(int notificationId)
        {
            await _service.MarkAsReadAsync(notificationId);
            return NoContent();
        }
    }
}