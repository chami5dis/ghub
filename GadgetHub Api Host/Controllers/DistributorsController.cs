using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing distributors.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DistributorsController : ControllerBase
    {
        private readonly IDistributorService _service;

        public DistributorsController(IDistributorService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all distributors. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistributorDto>>> GetAll()
        {
            var distributors = await _service.GetAllDistributorsAsync();
            return Ok(distributors);
        }

        /// <summary>
        /// Get a distributor by ID. (Admin or self)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpGet("{id}")]
        public async Task<ActionResult<DistributorDto>> GetById(int id)
        {
            var distributor = await _service.GetDistributorByIdAsync(id);
            if (distributor == null) return NotFound();
            return Ok(distributor);
        }

        /// <summary>
        /// Register a new distributor. (admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<ActionResult> Register([FromBody] CreateDistributorDto distributorDto)
        {
            try
            {
                await _service.AddDistributorAsync(distributorDto);
                return Ok(new { Message = "Distributor registered successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Update distributor information. (Distributor or admin)
        /// </summary>
        [Authorize(Roles = "Administrator,Distributor")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateDistributorDto distributorDto)
        {
            await _service.UpdateDistributorAsync(id, distributorDto);
            return NoContent();
        }

        /// <summary>
        /// Delete a distributor. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteDistributorAsync(id);
            return NoContent();
        }
    }
}