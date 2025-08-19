using GadgetHub_Web_Client.Pages.Customer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Cart
{
    [IgnoreAntiforgeryToken]
    public class BuyNowModel : CustomerPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public string? Error { get; set; }

        public BuyNowModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync(int productId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "You must be logged in as a customer to buy.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var addToCartData = new { productId = productId, quantity = 1 };
            var response = await client.PostAsJsonAsync("api/cart/add", addToCartData);

            if (response.IsSuccessStatusCode)
            {
                // Redirect to checkout page
                return RedirectToPage("/Orders/Checkout");
            }
            else
            {
                Error = "Failed to add product to cart for Buy Now.";
                return Page();
            }
        }
    }
}
