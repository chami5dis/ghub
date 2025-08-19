using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing quotation requests.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationRequestsController : ControllerBase
    {
        private readonly IQuotationRequestService _service;

        public QuotationRequestsController(IQuotationRequestService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all quotation requests. (Admin and Distributor)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuotationRequestDto>>> GetAll()
        {
            var requests = await _service.GetAllAsync();
            return Ok(requests);
        }

        /// <summary>
        /// Get quotation requests by order ID. (Admin and Distributor)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpGet("by-order/{orderId}")]
        public async Task<ActionResult<IEnumerable<QuotationRequestDto>>> GetByOrderId(int orderId)
        {
            var requests = await _service.GetByOrderIdAsync(orderId);
            return Ok(requests);
        }

        /// <summary>
        /// Add a new quotation request. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CreateQuotationRequestDto requestDto)
        {
            await _service.AddAsync(requestDto);
            return Ok(new { Message = "Quotation request added." });
        }

        /// <summary>
        /// Update the status of a quotation request. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPut("{requestId}/status")]
        public async Task<ActionResult> UpdateStatus(int requestId, [FromQuery] string status)
        {
            await _service.UpdateStatusAsync(requestId, status);
            return NoContent();
        }
    }
}