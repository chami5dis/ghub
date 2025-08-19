using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a quotation request for a product in an order.
    /// </summary>
    public class QuotationRequest
    {
        [Key]
        public int RequestID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int NeededQuantity { get; set; }
        public string Status { get; set; } // "Pending", "Completed"
    }
}