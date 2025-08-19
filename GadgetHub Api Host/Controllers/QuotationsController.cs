using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing quotations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationsController : ControllerBase
    {
        private readonly IQuotationService _service;

        public QuotationsController(IQuotationService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all quotations. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuotationDto>>> GetAll()
        {
            var quotations = await _service.GetAllAsync();
            return Ok(quotations);
        }

        /// <summary>
        /// Get quotations by request ID. (Admin or distributor)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpGet("by-request/{requestId}")]
        public async Task<ActionResult<IEnumerable<QuotationDto>>> GetByRequestId(int requestId)
        {
            var quotations = await _service.GetByRequestIdAsync(requestId);
            return Ok(quotations);
        }

        /// <summary>
        /// Add a new quotation. (Distributor only)
        /// </summary>
        [Authorize(Roles = "Distributor")]
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CreateQuotationDto quotationDto)
        {
            await _service.AddAsync(quotationDto);
            return Ok(new { Message = "Quotation added." });
        }

        /// <summary>
        /// Get all quotations by distributor ID. (Admin or distributor)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpGet("by-distributor/{distributorId}")]
        public async Task<ActionResult<IEnumerable<QuotationDto>>> GetByDistributorId(int distributorId)
        {
            // If the user is a distributor, ensure they can only access their own quotations
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            if (userRole == "Distributor" && userId != distributorId)
                return Forbid();

            var quotations = await _service.GetByDistributorIdAsync(distributorId);
            return Ok(quotations);
        }
    }
}