using GadgetHub_Web_Client.Pages.Customer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Orders
{
    [IgnoreAntiforgeryToken]
    public class CheckoutModel : CustomerPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<CartItem> CartItems { get; set; } = new();
        public decimal Total { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }

        [BindProperty]
        public string OrderAddress { get; set; } = "";

        [BindProperty]
        public string ContactNumber { get; set; } = "";

        public CheckoutModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            await LoadCart();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCart();

            if (string.IsNullOrWhiteSpace(OrderAddress) || string.IsNullOrWhiteSpace(ContactNumber))
            {
                Error = "Please fill all required fields.";
                return Page();
            }

            if (ContactNumber.Length != 10 || !ContactNumber.All(char.IsDigit) || !ContactNumber.StartsWith("0"))
            {
                Error = "Contact number must be 10 digits and start with 0 (e.g., 0771234567).";
                return Page();
            }

            var jwt = Request.Cookies["jwtToken"];
            var customerId = Request.Cookies["customerId"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(customerId))
            {
                Error = "Login required or customer ID missing.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var items = CartItems.Select(i => new
            {
                productID = i.ProductID,
                quantity = i.Quantity,
                price = i.Price
            }).ToList();

            var orderBody = new
            {
                customerID = int.Parse(customerId),
                orderAddress = OrderAddress,
                contactNumber = ContactNumber,
                items = items
            };

            var response = await client.PostAsJsonAsync("api/customerorders", orderBody);

            if (response.IsSuccessStatusCode)
            {
                // Clear the cart using the API
                var clearResponse = await client.DeleteAsync($"api/cart/clear/{customerId}");
                if (clearResponse.IsSuccessStatusCode)
                {
                    Message = "Order placed and cart cleared successfully!";
                    CartItems.Clear();
                    Total = 0;
                }
                else
                {
                    Message = "Order placed, but failed to clear cart.";
                }
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to place order. {resp}";
            }
            return Page();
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

            await LoadCart();
            return Page();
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

            await LoadCart();
            return Page();
        }

        private async Task LoadCart()
        {
            var jwt = Request.Cookies["jwtToken"];
            var customerId = Request.Cookies["customerId"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(customerId))
            {
                Error = "Login required or customer ID missing.";
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var response = await client.GetAsync($"api/cart/{customerId}");
            var responseText = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var cartItems = JsonSerializer.Deserialize<List<CartItem>>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CartItem>();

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
                            item.ImageFileName = $"{product.ProductID}.jpg";
                        }
                    }
                }

                CartItems = cartItems;
                Total = CartItems.Sum(i => i.Price * i.Quantity);
            }
            else
            {
                Error = $"Failed to load cart items. Status: {response.StatusCode}, Response: {responseText}";
            }
        }

        public class CartItem
        {
            public int CartItemID { get; set; }
            public int ProductID { get; set; }
            public int Quantity { get; set; }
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