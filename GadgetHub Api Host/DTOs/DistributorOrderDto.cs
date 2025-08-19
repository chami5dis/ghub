using System;

namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying distributor order information.
    /// </summary>
    public class DistributorOrderDto
    {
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