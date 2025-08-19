using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a customer order.
    /// </summary>
    public class CustomerOrder
    {
        [Key]
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public string OrderAddress { get; set; }
        public string ContactNumber { get; set; }
    }
}