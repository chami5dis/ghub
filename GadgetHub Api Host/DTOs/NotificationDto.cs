using System;

namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying notification information.
    /// </summary>
    public class NotificationDto
    {
        public int NotificationID { get; set; }
        public int CustomerID { get; set; }
        public string Message { get; set; }
        public bool ReadStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}