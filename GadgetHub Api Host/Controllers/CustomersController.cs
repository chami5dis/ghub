using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing customers.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all customers. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
        {
            var customers = await _service.GetAllCustomersAsync();
            return Ok(customers);
        }

        /// <summary>
        /// Get a customer by ID. (Admin or self)
        /// </summary>
        [Authorize(Roles = "Administrator,Customer")]
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            var customer = await _service.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        /// <summary>
        /// Register a new customer. (Public)
        /// </summary>
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> Register([FromBody] CreateCustomerDto customerDto)
        {
            try
            {
                await _service.AddCustomerAsync(customerDto);
                return Ok(new { Message = "Customer registered successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Update customer information. (Customer or admin)
        /// </summary>
        [Authorize(Roles = "Administrator,Customer")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateCustomerDto customerDto)
        {
            await _service.UpdateCustomerAsync(id, customerDto);
            return NoContent();
        }

        /// <summary>
        /// Delete a customer. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteCustomerAsync(id);
            return NoContent();
        }
    }
}