namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for creating quotation request.
    /// </summary>
    public class CreateQuotationRequestDto
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int NeededQuantity { get; set; }
        public string Status { get; set; } // Optional: default to "Pending" in service
    }
}