using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GadgetHub_Web_Client.Models;
using System.Net.Http.Json;
using System.Text.Json;
using GadgetHub_Web_Client.Pages.Customer;

namespace GadgetHub_Web_Client.Pages.Cart
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : CustomerPageModel
    {
        public List<CartItem> CartItems { get; set; } = new();
        public string? Error { get; set; }
        public bool IsCustomer { get; set; } = false;

        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var userRole = Request.Cookies["userRole"];
            IsCustomer = userRole == "Customer";

            if (!IsCustomer)
            {
                Error = "You must be logged in as a customer to view your cart.";
                return;
            }

            var jwt = Request.Cookies["jwtToken"];
            var customerId = Request.Cookies["customerId"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(customerId))
            {
                Error = "Login required or customer ID missing.";
                return;
            }

            try
            {
                var client = _httpClientFactory.CreateClient("GadgetHubApi");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
                var response = await client.GetAsync($"api/cart/{customerId}");
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var cartItems = JsonSerializer.Deserialize<List<CartItem>>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CartItem>();

                    // Fetch product info for each cart item
                    foreach (var item in cartItems)
                    {
                        var productResponse = await client.GetAsync($"api/products/{item.ProductID}");
                        if (productResponse.IsSuccessStatusCode)
                        {
                            var product = await productResponse.Content.ReadFromJsonAsync<Product>();
                            if (product != null)
                            {
                                item.ProductName = product.Name;
                                item.Price = product.Price;
                                item.ImageFileName = $"{product.ProductID}.jpg"; // or product.ImageFileName if you have it
                            }
                        }
                    }

                    CartItems = cartItems;
                }
                else
                {
                    Error = $"Failed to load cart items. Status: {response.StatusCode}, Response: {responseText}";
                }
            }
            catch (Exception ex)
            {
                Error = $"Error: {ex.Message}";
            }
        }

        public async Task<IActionResult> OnPostRemoveAsync(int cartItemId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
            var response = await client.DeleteAsync($"api/cart/remove/{cartItemId}");

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostClearAsync()
        {
            var customerId = Request.Cookies["customerId"];
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(customerId))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
            var response = await client.DeleteAsync($"api/cart/clear/{customerId}");

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCheckoutAsync()
        {
            // You can implement order placement here or redirect to a checkout page
            return RedirectToPage("/Orders/Checkout");
        }

        public class CartItem
        {
            public int CartItemID { get; set; }
            public int CartID { get; set; }
            public int ProductID { get; set; }
            public int Quantity { get; set; }
            // Extra fields for display
            public string? ProductName { get; set; }
            public decimal Price { get; set; }
            public string? ImageFileName { get; set; }
        }

        public class Product
        {
            public int ProductID { get; set; }
            public string? Name { get; set; }
            public decimal Price { get; set; }
            public string? ImageFileName { get; set; }
        }
    }
}