using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents a shopping cart for a customer.
    /// </summary>
    public class Cart
    {
        /// <summary>
        /// Primary key for the cart.
        /// </summary>
        [Key]
        public int CartID { get; set; }

        /// <summary>
        /// The customer who owns the cart.
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// The date and time the cart was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}