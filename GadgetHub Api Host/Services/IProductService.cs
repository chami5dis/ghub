using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;


namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for product business logic.
    /// </summary>
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        Task AddProductAsync(ProductDto productDto);
        Task UpdateProductAsync(ProductDto productDto);
        Task DeleteProductAsync(int id);
    }
}
