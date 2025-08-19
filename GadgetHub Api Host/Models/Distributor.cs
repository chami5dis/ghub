using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a distributor in the system.
    /// </summary>
    public class Distributor
    {
        /// <summary>
        /// Primary key for the distributor.
        /// </summary>
        [Key]
        public int DistributorID { get; set; }

        /// <summary>
        /// Username for login.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Hashed password for security.
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// Name of the distributor's company.
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Contact number of the distributor.
        /// </summary>
        public string ContactNumber { get; set; }

        /// <summary>
        /// Email address of the distributor.
        /// </summary>
        public string Email { get; set; }
    }
}