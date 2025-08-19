using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;


namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of product business logic.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _repository.GetAllAsync();
            // Map to DTOs (manual mapping for now)
            var productDtos = new List<ProductDto>();
            foreach (var p in products)
            {
                productDtos.Add(new ProductDto
                {
                    ProductID = p.ProductID,
                    Name = p.Name,
                    Brand = p.Brand,
                    Color = p.Color,
                    Size = p.Size,
                    Price = p.Price,
                    Details = p.Details
                });
            }
            return productDtos;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var p = await _repository.GetByIdAsync(id);
            if (p == null) return null;
            return new ProductDto
            {
                ProductID = p.ProductID,
                Name = p.Name,
                Brand = p.Brand,
                Color = p.Color,
                Size = p.Size,
                Price = p.Price,
                Details = p.Details
            };
        }

        public async Task AddProductAsync(ProductDto productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                Brand = productDto.Brand,
                Color = productDto.Color,
                Size = productDto.Size,
                Price = productDto.Price,
                Details = productDto.Details
            };
            await _repository.AddAsync(product);
        }

        public async Task UpdateProductAsync(ProductDto productDto)
        {
            var product = new Product
            {
                ProductID = productDto.ProductID,
                Name = productDto.Name,
                Brand = productDto.Brand,
                Color = productDto.Color,
                Size = productDto.Size,
                Price = productDto.Price,
                Details = productDto.Details
            };
            await _repository.UpdateAsync(product);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
