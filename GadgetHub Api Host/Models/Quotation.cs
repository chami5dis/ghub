using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a quotation from a distributor.
    /// </summary>
    public class Quotation
    {
        [Key]
        public int QuotationID { get; set; }
        public int RequestID { get; set; }
        public int DistributorID { get; set; }
        public DateTime QuotationDate { get; set; }
        public decimal PricePerUnit { get; set; }
        public int QuantityAvailable { get; set; }
        public int? EstimatedDeliveryDays { get; set; }
    }
}