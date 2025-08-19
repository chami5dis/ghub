using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a notification sent to a customer.
    /// </summary>
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }
        public int CustomerID { get; set; }
        public string Message { get; set; }
        public bool ReadStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}