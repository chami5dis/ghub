using GadgetHub_Web_Client.Pages.Customer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Orders
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : CustomerPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<CustomerOrder> Orders { get; set; } = new();
        public string? Error { get; set; }
        public string? Message { get; set; }

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            var customerId = Request.Cookies["customerId"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(customerId))
            {
                Error = "Login required.";
                return;
            }

            try
            {
                var client = _httpClientFactory.CreateClient("GadgetHubApi");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
                var response = await client.GetAsync($"api/customerorders/by-customer/{customerId}");
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Orders = JsonSerializer.Deserialize<List<CustomerOrder>>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerOrder>();
                }
                else
                {
                    Error = $"Failed to load orders. Status: {response.StatusCode}, Response: {responseText}";
                }
            }
            catch (Exception ex)
            {
                Error = $"Error: {ex.Message}";
            }
        }

        public async Task<IActionResult> OnPostCancelAsync(int orderId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            // Build the full URL with all query parameters
            var url = $"api/customerorders/{orderId}/status?status=Cancelled&estimatedDeliveryDate=";

            // Send an explicit empty JSON body
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                Message = "Order cancelled successfully.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to cancel order. Status: {response.StatusCode}, Response: {resp}";
            }

            await OnGetAsync(); // Refresh orders
            return Page();
        }

        public class CustomerOrder
        {
            public int OrderID { get; set; }
            public string? Status { get; set; }
            public decimal TotalAmount { get; set; }
            public DateTime OrderDate { get; set; }
            public string? EstimatedDeliveryDate { get; set; }
        }
    }
}