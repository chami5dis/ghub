namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for updating administrator information.
    /// </summary>
    public class UpdateAdministratorDto
    {
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
    }
}