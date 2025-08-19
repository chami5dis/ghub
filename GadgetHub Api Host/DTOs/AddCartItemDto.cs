namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for adding a new item to the cart.
    /// </summary>
    public class AddCartItemDto
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }
}