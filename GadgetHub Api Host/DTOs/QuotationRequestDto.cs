namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying quotation request information.
    /// </summary>
    public class QuotationRequestDto
    {
        public int RequestID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int NeededQuantity { get; set; }
        public string Status { get; set; }
    }
}