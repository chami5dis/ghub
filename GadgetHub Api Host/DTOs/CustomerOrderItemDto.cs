namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying customer order item information.
    /// </summary>
    public class CustomerOrderItemDto
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}