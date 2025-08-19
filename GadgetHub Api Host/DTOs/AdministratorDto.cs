namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// Data Transfer Object for displaying administrator information.
    /// </summary>
    public class AdministratorDto
    {
        public int AdminID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
    }
}