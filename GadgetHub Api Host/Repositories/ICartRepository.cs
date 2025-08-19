using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host.Repositories
{
    /// <summary>
    /// Interface for cart data access.
    /// </summary>
    public interface ICartRepository
    {
        /// <summary>
        /// Gets the cart for a specific customer.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        /// <returns>The cart, or null if not found.</returns>
        Task<Cart> GetCartByCustomerIdAsync(int customerId);

        /// <summary>
        /// Creates a new cart for a customer.
        /// </summary>
        /// <param name="cart">The cart to create.</param>
        Task CreateCartAsync(Cart cart);

        /// <summary>
        /// Gets all items in a cart.
        /// </summary>
        /// <param name="cartId">The ID of the cart.</param>
        /// <returns>List of cart items.</returns>
        Task<IEnumerable<CartItem>> GetCartItemsAsync(int cartId);

        /// <summary>
        /// Adds an item to the cart.
        /// </summary>
        /// <param name="cartItem">The cart item to add.</param>
        Task AddCartItemAsync(CartItem cartItem);

        /// <summary>
        /// Removes an item from the cart.
        /// </summary>
        /// <param name="cartItemId">The ID of the cart item to remove.</param>
        Task RemoveCartItemAsync(int cartItemId);

        /// <summary>
        /// Clears all items from a cart.
        /// </summary>
        /// <param name="cartId">The ID of the cart.</param>
        Task ClearCartAsync(int cartId);
    }
}