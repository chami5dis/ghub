using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GadgetHub_Web_Client.Models;
using System.Net.Http.Json;
using GadgetHub_Web_Client.Pages.Customer;

namespace GadgetHub_Web_Client.Pages.Cart
{
    [IgnoreAntiforgeryToken]
    public class AddModel : CustomerPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public Product? Product { get; set; }
        [BindProperty]
        public int Quantity { get; set; } = 1;
        public string? Error { get; set; }
        public string? Message { get; set; }

        public AddModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync(int productId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "You must be logged in as a customer to add to cart.";
                return Page();
            }

            // Get product info from API
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            var response = await client.GetAsync($"api/products/{productId}");
            if (response.IsSuccessStatusCode)
            {
                Product = await response.Content.ReadFromJsonAsync<Product>();
            }
            else
            {
                Error = "Product not found.";
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int productId)
        {
            var customerId = Request.Cookies["customerId"];
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(jwt))
            {
                Error = "You must be logged in as a customer to add to cart.";
                return Page();
            }

            if (Quantity < 1) Quantity = 1;

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var addToCartData = new { productId = productId, quantity = Quantity };
            var response = await client.PostAsJsonAsync("api/cart/add", addToCartData);

            if (response.IsSuccessStatusCode)
            {
                Message = "Product added to cart!";
                return RedirectToPage("/Cart/Index");
            }
            else
            {
                Error = "Failed to add product to cart.";
                return Page();
            }
        }
    }
}