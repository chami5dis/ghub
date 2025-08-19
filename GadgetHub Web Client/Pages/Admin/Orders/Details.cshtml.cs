using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Admin.Orders
{
    [IgnoreAntiforgeryToken]
    public class DetailsModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public OrderDetails? Order { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public string? Error { get; set; }

        public DetailsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync(int id)
        {
            var jwt = Request.Cookies["jwtToken"];
            var role = Request.Cookies["userRole"];
            if (string.IsNullOrEmpty(jwt) || role != "Admin")
            {
                Error = "Login required.";
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            // Get order summary
            var response = await client.GetAsync($"api/customerorders/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Order = JsonSerializer.Deserialize<OrderDetails>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            else
            {
                Error = "Failed to load order details.";
                return;
            }

            // Get order items
            var itemsResponse = await client.GetAsync($"api/customerorders/{id}/items");
            if (itemsResponse.IsSuccessStatusCode)
            {
                var itemsJson = await itemsResponse.Content.ReadAsStringAsync();
                Items = JsonSerializer.Deserialize<List<OrderItem>>(itemsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<OrderItem>();

                // Fetch product names for each item
                foreach (var item in Items)
                {
                    var productResponse = await client.GetAsync($"api/products/{item.ProductID}");
                    if (productResponse.IsSuccessStatusCode)
                    {
                        var product = await productResponse.Content.ReadFromJsonAsync<Product>();
                        if (product != null)
                        {
                            item.ProductName = product.Name;
                        }
                    }
                }
            }
        }

        public class OrderDetails
        {
            public int OrderID { get; set; }
            public string? Status { get; set; }
            public decimal TotalAmount { get; set; }
            public DateTime OrderDate { get; set; }
            public string? EstimatedDeliveryDate { get; set; }
            public string? OrderAddress { get; set; }
            public string? ContactNumber { get; set; }
        }

        public class OrderItem
        {
            public int ProductID { get; set; }
            public string? ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        public class Product
        {
            public int ProductID { get; set; }
            public string? Name { get; set; }
        }
    }
}