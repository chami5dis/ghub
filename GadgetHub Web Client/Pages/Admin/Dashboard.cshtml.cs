using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace GadgetHub_Web_Client.Pages.Admin
{
    public class DashboardModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public int CustomerCount { get; set; }
        public int DistributorCount { get; set; }
        public int AdminCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
        public int PendingOrderCount { get; set; }
        public int QuotationRequestCount { get; set; }
        public int DistributorOrderCount { get; set; }

        public DashboardModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                // Not logged in, redirect to login
                Response.Redirect("/Account/AdminLogin");
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            CustomerCount = await GetCountAsync(client, "api/customers");
            DistributorCount = await GetCountAsync(client, "api/distributors");
            AdminCount = await GetCountAsync(client, "api/administrators");
            ProductCount = await GetCountAsync(client, "api/products");
            OrderCount = await GetCountAsync(client, "api/customerorders");
            QuotationRequestCount = await GetCountAsync(client, "api/quotationrequests");
            DistributorOrderCount = await GetCountAsync(client, "api/distributororders");

            // For pending orders, filter in C#
            PendingOrderCount = await GetPendingOrderCountAsync(client, "api/customerorders");
        }

        private async Task<int> GetCountAsync(HttpClient client, string endpoint)
        {
            var resp = await client.GetAsync(endpoint);
            if (!resp.IsSuccessStatusCode) return 0;
            var json = await resp.Content.ReadAsStringAsync();
            var arr = JsonDocument.Parse(json).RootElement;
            if (arr.ValueKind == JsonValueKind.Array)
                return arr.GetArrayLength();
            return 0;
        }

        private async Task<int> GetPendingOrderCountAsync(HttpClient client, string endpoint)
        {
            var resp = await client.GetAsync(endpoint);
            if (!resp.IsSuccessStatusCode) return 0;
            var json = await resp.Content.ReadAsStringAsync();
            var arr = JsonDocument.Parse(json).RootElement;
            if (arr.ValueKind != JsonValueKind.Array) return 0;
            int count = 0;
            foreach (var order in arr.EnumerateArray())
            {
                if (order.TryGetProperty("status", out var statusProp) && statusProp.GetString() == "Pending")
                    count++;
            }
            return count;
        }
    }
}