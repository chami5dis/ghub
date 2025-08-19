using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing distributor orders.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DistributorOrdersController : ControllerBase
    {
        private readonly IDistributorOrderService _service;

        public DistributorOrdersController(IDistributorOrderService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all distributor orders. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistributorOrderDto>>> GetAll()
        {
            var orders = await _service.GetAllAsync();
            return Ok(orders);
        }

        /// <summary>
        /// Get distributor orders by distributor ID. (Admin or distributor)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpGet("by-distributor/{distributorId}")]
        public async Task<ActionResult<IEnumerable<DistributorOrderDto>>> GetByDistributorId(int distributorId)
        {
            var orders = await _service.GetByDistributorIdAsync(distributorId);
            return Ok(orders);
        }

        /// <summary>
        /// Add a new distributor order. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CreateDistributorOrderDto orderDto)
        {
            await _service.AddAsync(orderDto);
            return Ok(new { Message = "Distributor order added." });
        }

        /// <summary>
        /// Update the status of a distributor order. (Admin or distributor)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpPut("{distributorOrderId}/status")]
        public async Task<ActionResult> UpdateStatus(int distributorOrderId, [FromQuery] string status, [FromQuery] string distributorOrderRef = null)
        {
            await _service.UpdateStatusAsync(distributorOrderId, status, distributorOrderRef);
            return NoContent();
        }
    }
}