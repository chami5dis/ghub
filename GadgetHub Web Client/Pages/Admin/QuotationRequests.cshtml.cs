using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class QuotationRequestsModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<QuotationRequest> QuotationRequests { get; set; } = new();
        public Dictionary<int, Product> Products { get; set; } = new();
        public string? Error { get; set; }
        public string? Message { get; set; }

        public QuotationRequestsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            // Get all quotation requests
            var qrResp = await client.GetAsync("api/quotationrequests");
            if (qrResp.IsSuccessStatusCode)
            {
                var qrJson = await qrResp.Content.ReadAsStringAsync();
                QuotationRequests = JsonSerializer.Deserialize<List<QuotationRequest>>(qrJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<QuotationRequest>();
            }
            else
            {
                Error = "Failed to load quotation requests.";
                return;
            }

            // Get all products (for name, price, image)
            var prodResp = await client.GetAsync("api/products");
            if (prodResp.IsSuccessStatusCode)
            {
                var prodJson = await prodResp.Content.ReadAsStringAsync();
                var products = JsonSerializer.Deserialize<List<Product>>(prodJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Product>();
                Products = products.ToDictionary(p => p.ProductID, p => p);
            }
        }

        public async Task<IActionResult> OnPostMarkAsCompletedAsync(int requestId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                await OnGetAsync();
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            // Mark as completed (update status)
            var url = $"api/quotationrequests/{requestId}/status?status=Completed";
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                Message = "Marked as completed.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to mark as completed. Status: {response.StatusCode}, Response: {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        public class QuotationRequest
        {
            public int RequestID { get; set; }
            public int OrderID { get; set; }
            public int ProductID { get; set; }
            public int NeededQuantity { get; set; }
            public string? Status { get; set; }
        }

        public class Product
        {
            public int ProductID { get; set; }
            public string? Name { get; set; }
            public double Price { get; set; }
        }
    }
}