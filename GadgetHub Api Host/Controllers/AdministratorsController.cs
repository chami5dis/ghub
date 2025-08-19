using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.Services;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace GadgetHub_Api_Host.Controllers
{
    /// <summary>
    /// API endpoints for managing administrators.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AdministratorsController : ControllerBase
    {
        private readonly IAdministratorService _service;

        public AdministratorsController(IAdministratorService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all administrators. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdministratorDto>>> GetAll()
        {
            var admins = await _service.GetAllAdministratorsAsync();
            return Ok(admins);
        }

        /// <summary>
        /// Get an administrator by ID. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet("{id}")]
        public async Task<ActionResult<AdministratorDto>> GetById(int id)
        {
            var admin = await _service.GetAdministratorByIdAsync(id);
            if (admin == null) return NotFound();
            return Ok(admin);
        }

        /// <summary>
        /// Register a new administrator. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<ActionResult> Register([FromBody] CreateAdministratorDto administratorDto)
        {
            try
            {
                await _service.AddAdministratorAsync(administratorDto);
                return Ok(new { Message = "Administrator registered successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Update administrator information. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateAdministratorDto administratorDto)
        {
            await _service.UpdateAdministratorAsync(id, administratorDto);
            return NoContent();
        }

        /// <summary>
        /// Delete an administrator. (Admin only)
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteAdministratorAsync(id);
            return NoContent();
        }
    }
}