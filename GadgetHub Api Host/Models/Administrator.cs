using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents an administrator in the system.
    /// </summary>
    public class Administrator
    {
        /// <summary>
        /// Primary key for the administrator.
        /// </summary>
        [Key]
        public int AdminID { get; set; }

        /// <summary>
        /// Username for login.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Hashed password for security.
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// Full name of the administrator.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Contact number of the administrator.
        /// </summary>
        public string ContactNumber { get; set; }

        /// <summary>
        /// Email address of the administrator.
        /// </summary>
        public string Email { get; set; }
    }
}