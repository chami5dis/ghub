using System;

namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying quotation information.
    /// </summary>
    public class QuotationDto
    {
        public int QuotationID { get; set; }
        public int RequestID { get; set; }
        public int DistributorID { get; set; }
        public DateTime QuotationDate { get; set; }
        public decimal PricePerUnit { get; set; }
        public int QuantityAvailable { get; set; }
        public int? EstimatedDeliveryDays { get; set; }
    }
}