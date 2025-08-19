namespace GadgetHub_Api_Host.DTOs
{
    /// <summary>
    /// DTO for creating a new administrator.
    /// </summary>
    public class CreateAdministratorDto
    {
        public string Username { get; set; }
        public string Password { get; set; } // Plain password, will be hashed
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
    }
}