using GadgetHub_Api_Host.Data;
using GadgetHub_Api_Host.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GadgetHub_Api_Host.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly GadgetHubDbContext _context;

        public AuthController(IConfiguration config, GadgetHubDbContext context)
        {
            _config = config;
            _context = context;
        }

        /// <summary>
        /// Administrator login
        /// </summary>
        [AllowAnonymous] ///public
        [HttpPost("admin-login")]
        public IActionResult AdminLogin([FromBody] LoginDto login)
        {
            var admin = _context.Administrators.FirstOrDefault(a => a.Username == login.Username);
            if (admin == null || !PasswordHelper.VerifyPassword(login.Password, admin.PasswordHash))
                return Unauthorized("Invalid credentials");

            return Ok(GenerateToken(admin.AdminID.ToString(), "Administrator"));
        }

        /// <summary>
        /// Customer login
        /// </summary>
        [AllowAnonymous] ///public
        [HttpPost("customer-login")]
        public IActionResult CustomerLogin([FromBody] LoginDto login)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Username == login.Username);
            if (customer == null || !PasswordHelper.VerifyPassword(login.Password, customer.PasswordHash))
                return Unauthorized("Invalid credentials");

            return Ok(GenerateToken(customer.CustomerID.ToString(), "Customer"));
        }

        /// <summary>
        /// Distributor login
        /// </summary>
        [AllowAnonymous] ///public
        [HttpPost("distributor-login")]
        public IActionResult DistributorLogin([FromBody] LoginDto login)
        {
            var distributor = _context.Distributors.FirstOrDefault(d => d.Username == login.Username);
            if (distributor == null || !PasswordHelper.VerifyPassword(login.Password, distributor.PasswordHash))
                return Unauthorized("Invalid credentials");

            return Ok(GenerateToken(distributor.DistributorID.ToString(), "Distributor"));
        }

        private object GenerateToken(string userId, string role)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Role, role)
        };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpiresInMinutes"])),
                signingCredentials: creds
            );

            return new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                role = role,
                userId = userId
            };
        }
    }
}
