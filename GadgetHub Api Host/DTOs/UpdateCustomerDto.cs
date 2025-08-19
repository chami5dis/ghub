namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for updating customer information.
    /// </summary>
    public class UpdateCustomerDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
    }
}