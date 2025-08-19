using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing shopping carts.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all items in the customer's cart.
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpGet("{customerId}")]
        public async Task<ActionResult<IEnumerable<CartItemDto>>> GetCartItems(int customerId)
        {
            var items = await _service.GetCartItemsAsync(customerId);
            return Ok(items);
        }

        /// <summary>
        /// Add an item to the cart.
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpPost("add")]
        public async Task<ActionResult> AddCartItem([FromBody] AddCartItemDto addCartItemDto)
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            await _service.AddCartItemAsync(customerId, addCartItemDto);
            return Ok(new { Message = "Item added to cart." });
        }

        /// <summary>
        /// Remove an item from the cart.
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpDelete("remove/{cartItemId}")]
        public async Task<ActionResult> RemoveCartItem(int cartItemId)
        {
            await _service.RemoveCartItemAsync(cartItemId);
            return NoContent();
        }

        /// <summary>
        /// Clear all items from the customer's cart.
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpDelete("clear/{customerId}")]
        public async Task<ActionResult> ClearCart(int customerId)
        {
            await _service.ClearCartAsync(customerId);
            return NoContent();
        }
    }
}