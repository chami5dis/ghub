using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents an order placed with a distributor.
    /// </summary>
    public class DistributorOrder
    {
        [Key]
        public int DistributorOrderID { get; set; }
        public int QuotationID { get; set; }
        public int DistributorID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public int CustomerOrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string DistributorOrderRef { get; set; }
    }
}