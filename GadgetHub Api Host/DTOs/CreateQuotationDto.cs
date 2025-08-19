namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for creating a new quotation.
    /// </summary>
    public class CreateQuotationDto
    {
        public int RequestID { get; set; }
        public int DistributorID { get; set; }
        public decimal PricePerUnit { get; set; }
        public int QuantityAvailable { get; set; }
        public int? EstimatedDeliveryDays { get; set; }
    }
}