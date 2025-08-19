using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Services;
using Microsoft.AspNetCore.Authorization;


namespace GadgetHub_Api_Host.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all products.
        /// </summary>
        [AllowAnonymous] ///public
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _service.GetAllProductsAsync();
            return Ok(products);
        }

        /// <summary>
        /// Get a product by ID.
        /// </summary>
        [AllowAnonymous] ///public
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _service.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        /// <summary>
        /// Add a new product.
        /// </summary>
        [Authorize(Roles = "Administrator")] /// only administrators can use this
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CreateProductDto productDto)
        {
            var newProduct = new ProductDto
            {
                Name = productDto.Name,
                Brand = productDto.Brand,
                Color = productDto.Color,
                Size = productDto.Size,
                Price = productDto.Price,
                Details = productDto.Details
            };

            await _service.AddProductAsync(newProduct);

            return Ok(new { Message = "Product created successfully." });
        }

        /// <summary>
        /// Update a product.
        /// </summary>
        [Authorize(Roles = "Administrator")] /// only administrators can use this
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateProductDto productDto)
        {
            // Optionally, check if product exists first
            var existing = await _service.GetProductByIdAsync(id);
            if (existing == null) return NotFound();

            var updatedProduct = new ProductDto
            {
                ProductID = id,
                Name = productDto.Name,
                Brand = productDto.Brand,
                Color = productDto.Color,
                Size = productDto.Size,
                Price = productDto.Price,
                Details = productDto.Details
            };

            await _service.UpdateProductAsync(updatedProduct);
            return NoContent();
        }

        /// <summary>
        /// Delete a product.
        /// </summary>
        [Authorize(Roles = "Administrator")] /// only administrators can use this
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteProductAsync(id);
            return NoContent();
        }

        /// <summary>
        /// import an array of products.
        /// </summary>
        [Authorize(Roles = "Administrator")] /// only administrators can use this
        [HttpPost("import")]
        public async Task<IActionResult> ImportProducts([FromBody] List<BulkProductDto> products)
        {
            if (products == null || products.Count == 0)
                return BadRequest("No products provided.");

            int importedCount = 0;

            foreach (var dto in products)
            {
                // You can add validation here if needed
                await _service.AddProductAsync(new ProductDto
                {
                    Name = dto.Name,
                    Brand = dto.Brand,
                    Color = dto.Color,
                    Size = dto.Size,
                    Price = dto.Price,
                    Details = dto.Details
                });
                importedCount++;
            }

            return Ok(new { Count = importedCount, Message = "Products imported successfully." });
        }
    }
}
