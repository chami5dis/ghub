using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing customer orders.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerOrdersController : ControllerBase
    {
        private readonly ICustomerOrderService _service;

        public CustomerOrdersController(ICustomerOrderService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all customer orders. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerOrderDto>>> GetAll()
        {
            var orders = await _service.GetAllOrdersAsync();
            return Ok(orders);
        }

        /// <summary>
        /// Get all orders for a specific customer. (Admin or customer)
        /// </summary>
        [Authorize(Roles = "Administrator,Customer")]
        [HttpGet("by-customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<CustomerOrderDto>>> GetOrdersByCustomerId(int customerId)
        {
            // If the user is a customer, ensure they can only access their own orders
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            if (userRole == "Customer" && userId != customerId)
                return Forbid();

            var orders = await _service.GetOrdersByCustomerIdAsync(customerId);
            return Ok(orders);
        }

        /// <summary>
        /// Get a customer order by ID. (Admin or customer)
        /// </summary>
        [Authorize(Roles = "Administrator,Customer")]
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerOrderDto>> GetById(int id)
        {
            var order = await _service.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        /// <summary>
        /// Place a new customer order. (Customer only)
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<ActionResult> PlaceOrder([FromBody] CreateCustomerOrderDto orderDto)
        {
            await _service.AddOrderAsync(orderDto);
            return Ok(new { Message = "Order placed successfully." });
        }

        /// <summary>
        /// Update order status. (Admin or customer)
        /// </summary>
        [Authorize(Roles = "Administrator,Customer")]
        [HttpPut("{orderId}/status")]
        public async Task<ActionResult> UpdateStatus(int orderId, [FromQuery] string status, [FromQuery] System.DateTime? estimatedDeliveryDate = null)
        {
            await _service.UpdateOrderStatusAsync(orderId, status, estimatedDeliveryDate);
            return NoContent();
        }

        /// <summary>
        /// Get all items in a customer order. (Admin or customer)
        /// </summary>
        [Authorize(Roles = "Administrator,Customer")]
        [HttpGet("{orderId}/items")]
        public async Task<ActionResult<IEnumerable<CustomerOrderItemDto>>> GetOrderItems(int orderId)
        {
            var items = await _service.GetOrderItemsAsync(orderId);
            return Ok(items);
        }
    }
}