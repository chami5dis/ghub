namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for creating a new notification.
    /// </summary>
    public class CreateNotificationDto
    {
        public int CustomerID { get; set; }
        public string Message { get; set; }
        // No NotificationID, ReadStatus, or CreatedAt needed from client
    }
}