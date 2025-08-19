using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a customer in the system.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Primary key for the customer.
        /// </summary>
        [Key]
        public int CustomerID { get; set; }

        /// <summary>
        /// Username for login.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Hashed password for security.
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// Full name of the customer.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Email address of the customer.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Address of the customer.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Contact number of the customer.
        /// </summary>
        public string ContactNumber { get; set; }
    }
}