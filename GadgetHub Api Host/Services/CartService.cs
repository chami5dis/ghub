using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;
using GadgetHub_Api_Host.Models;
using GadgetHub_Api_Host.Repositories;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Implementation of cart business logic.
    /// </summary>
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;

        public CartService(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CartItemDto>> GetCartItemsAsync(int customerId)
        {
            var cart = await _repository.GetCartByCustomerIdAsync(customerId);
            if (cart == null) return new List<CartItemDto>();

            var items = await _repository.GetCartItemsAsync(cart.CartID);
            var dtos = new List<CartItemDto>();
            foreach (var item in items)
            {
                dtos.Add(new CartItemDto
                {
                    CartItemID = item.CartItemID,
                    CartID = item.CartID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity
                });
            }
            return dtos;
        }

        public async Task AddCartItemAsync(int customerId, AddCartItemDto addCartItemDto)
        {
            // Find or create the cart for this customer
            var cart = await _repository.GetCartByCustomerIdAsync(customerId);
            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerID = customerId,
                    CreatedAt = DateTime.UtcNow
                };
                await _repository.CreateCartAsync(cart); 
            }

            var cartItem = new CartItem
            {
                CartID = cart.CartID,
                ProductID = addCartItemDto.ProductID,
                Quantity = addCartItemDto.Quantity
            };
            await _repository.AddCartItemAsync(cartItem);
        }

        public async Task RemoveCartItemAsync(int cartItemId)
        {
            await _repository.RemoveCartItemAsync(cartItemId);
        }

        public async Task ClearCartAsync(int customerId)
        {
            var cart = await _repository.GetCartByCustomerIdAsync(customerId);
            if (cart != null)
            {
                await _repository.ClearCartAsync(cart.CartID);
            }
        }
    }
}