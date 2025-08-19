namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for updating distributor information.
    /// </summary>
    public class UpdateDistributorDto
    {
        public string CompanyName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
    }
}