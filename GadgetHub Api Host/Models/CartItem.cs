using System.ComponentModel.DataAnnotations;

namespace GadgetHub_Api_Host.Models
{
    /// <summary>
    /// Represents an item in a shopping cart.
    /// </summary>
    public class CartItem
    {
        /// <summary>
        /// Primary key for the cart item.
        /// </summary>
        [Key]
        public int CartItemID { get; set; }

        /// <summary>
        /// The cart to which this item belongs.
        /// </summary>
        public int CartID { get; set; }

        /// <summary>
        /// The product in the cart.
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// The quantity of the product.
        /// </summary>
        public int Quantity { get; set; }
    }
}