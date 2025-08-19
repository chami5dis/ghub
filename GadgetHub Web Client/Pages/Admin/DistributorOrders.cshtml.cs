using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class DistributorOrdersModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<DistributorOrder> Orders { get; set; } = new();
        public List<Distributor> Distributors { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public string? Error { get; set; }

        public DistributorOrdersModel(IHttpClientFactory httpClientFactory)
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

            // Get distributor orders
            var oResp = await client.GetAsync("api/distributororders");
            if (oResp.IsSuccessStatusCode)
            {
                var oJson = await oResp.Content.ReadAsStringAsync();
                Orders = JsonSerializer.Deserialize<List<DistributorOrder>>(oJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DistributorOrder>();
            }
            else
            {
                Error = "Failed to load distributor orders.";
            }

            // Get distributors
            var dResp = await client.GetAsync("api/distributors");
            if (dResp.IsSuccessStatusCode)
            {
                var dJson = await dResp.Content.ReadAsStringAsync();
                Distributors = JsonSerializer.Deserialize<List<Distributor>>(dJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Distributor>();
            }
            else
            {
                Distributors = new List<Distributor>();
            }

            // Get products
            var pResp = await client.GetAsync("api/products");
            if (pResp.IsSuccessStatusCode)
            {
                var pJson = await pResp.Content.ReadAsStringAsync();
                Products = JsonSerializer.Deserialize<List<Product>>(pJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Product>();
            }
            else
            {
                Products = new List<Product>();
            }
        }

        public async Task<IActionResult> OnPostCancelAsync(int distributorOrderId)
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

            // Cancel distributor order (set status to Cancelled)
            var url = $"api/distributororders/{distributorOrderId}/status?status=Cancelled";
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to cancel distributor order. Status: {response.StatusCode}, Response: {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        public class DistributorOrder
        {
            public int DistributorOrderID { get; set; }
            public int DistributorID { get; set; }
            public int ProductID { get; set; }
            public int Quantity { get; set; }
            public string? Status { get; set; }
            public string? DistributorOrderRef { get; set; }
            public DateTime OrderDate { get; set; }
        }

        public class Distributor
        {
            public int DistributorID { get; set; }
            public string? Username { get; set; }
            public string? CompanyName { get; set; }
        }

        public class Product
        {
            public int ProductID { get; set; }
            public string? Name { get; set; }
            public double Price { get; set; }
        }
    }
}