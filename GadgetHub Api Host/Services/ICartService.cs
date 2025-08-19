using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for cart business logic.
    /// </summary>
    public interface ICartService
    {
        /// <summary>
        /// Gets all items in the customer's cart.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        /// <returns>List of cart items.</returns>
        Task<IEnumerable<CartItemDto>> GetCartItemsAsync(int customerId);

        /// <summary>
        /// Adds an item to the customer's cart.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        /// <param name="addCartItemDto">The item to add.</param>
        Task AddCartItemAsync(int customerId, AddCartItemDto addCartItemDto);

        /// <summary>
        /// Removes an item from the cart.
        /// </summary>
        /// <param name="cartItemId">The ID of the cart item to remove.</param>
        Task RemoveCartItemAsync(int cartItemId);

        /// <summary>
        /// Clears all items from the customer's cart.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        Task ClearCartAsync(int customerId);
    }
}