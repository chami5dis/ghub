using System.Collections.Generic;

namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for creating a new customer order.
    /// </summary>
    public class CreateCustomerOrderDto
    {
        public int CustomerID { get; set; }
        public string OrderAddress { get; set; }
        public string ContactNumber { get; set; }
        public List<CreateCustomerOrderItemDto> Items { get; set; }
    }

    public class CreateCustomerOrderItemDto
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}