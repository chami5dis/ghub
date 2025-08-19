namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying distributor information.
    /// </summary>
    public class DistributorDto
    {
        public int DistributorID { get; set; }
        public string Username { get; set; }
        public string CompanyName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
    }
}