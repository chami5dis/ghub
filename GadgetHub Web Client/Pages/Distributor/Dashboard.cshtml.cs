using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Distributor
{
    [IgnoreAntiforgeryToken]
    public class DashboardModel : DistributorPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<QuotationRequest> QuotationRequests { get; set; } = new();
        public List<Quotation> MyQuotations { get; set; } = new();
        public List<DistributorOrder> MyOrders { get; set; } = new();
        public Dictionary<int, Product> ProductsLookup { get; set; } = new();
        public string? Error { get; set; }
        public string? Message { get; set; }

        public DashboardModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            var distributorId = Request.Cookies["distributorId"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(distributorId))
            {
                Error = "Login required.";
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var qrResp = await client.GetAsync("api/quotationrequests");
            if (qrResp.IsSuccessStatusCode)
            {
                var qrJson = await qrResp.Content.ReadAsStringAsync();
                QuotationRequests = JsonSerializer.Deserialize<List<QuotationRequest>>(qrJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<QuotationRequest>();
            }

            var qResp = await client.GetAsync($"api/quotations/by-distributor/{distributorId}");
            if (qResp.IsSuccessStatusCode)
            {
                var qJson = await qResp.Content.ReadAsStringAsync();
                MyQuotations = JsonSerializer.Deserialize<List<Quotation>>(qJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Quotation>();
            }

            var oResp = await client.GetAsync($"api/distributororders/by-distributor/{distributorId}");
            if (oResp.IsSuccessStatusCode)
            {
                var oJson = await oResp.Content.ReadAsStringAsync();
                MyOrders = JsonSerializer.Deserialize<List<DistributorOrder>>(oJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DistributorOrder>();
            }

            var prodResp = await client.GetAsync("api/products");
            if (prodResp.IsSuccessStatusCode)
            {
                var prodJson = await prodResp.Content.ReadAsStringAsync();
                var allProducts = JsonSerializer.Deserialize<List<Product>>(prodJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Product>();
                ProductsLookup = allProducts.ToDictionary(p => p.ProductID);
            }
        }

        public async Task<IActionResult> OnPostRespondAsync(int requestId, decimal pricePerUnit, int quantityAvailable, int estimatedDeliveryDays)
        {
            var jwt = Request.Cookies["jwtToken"];
            var distributorId = Request.Cookies["distributorId"];
            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(distributorId))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);


            if (string.IsNullOrWhiteSpace(pricePerUnit.ToString()) || string.IsNullOrWhiteSpace(quantityAvailable.ToString()) || string.IsNullOrWhiteSpace(estimatedDeliveryDays.ToString()))
            {
                Error = "Please fill all fields to send a quotation.";
                await OnGetAsync();
                return Page();
            }

            if (pricePerUnit <= 0 || quantityAvailable <= 0 || estimatedDeliveryDays <= 0)
            {
                Error = "Invalid data found. All the data should be grater 0 ";
                await OnGetAsync();
                return Page();
            }

            var body = new
            {
                requestId = requestId,
                distributorId = int.Parse(distributorId),
                pricePerUnit,
                quantityAvailable,
                estimatedDeliveryDays
            };

            var response = await client.PostAsJsonAsync("api/quotations", body);

            if (response.IsSuccessStatusCode)
            {
                Message = "Quotation sent successfully.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to send quotation. {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostConfirmOrderAsync(int orderId, string orderRef)
        {
            if (string.IsNullOrEmpty(orderRef))
            {
                Error = "Order Ref is required.";
                await OnGetAsync();
                return Page();
            }

            var jwt = Request.Cookies["jwtToken"];
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var url = $"api/distributororders/{orderId}/status?status=Confirmed&distributorOrderRef={orderRef}";
            var response = await client.PutAsync(url, null);

            if (response.IsSuccessStatusCode)
            {
                Message = $"Order {orderId} confirmed successfully.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to confirm order. {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostCancelOrderAsync(int orderId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var url = $"api/distributororders/{orderId}/status?status=Cancelled&distributorOrderRef=";
            var response = await client.PutAsync(url, null);

            if (response.IsSuccessStatusCode)
            {
                Message = $"Order {orderId} cancelled successfully.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to cancel order. {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int orderId, string newStatus, string distributorOrderRef)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var url = $"api/distributororders/{orderId}/status?status={newStatus}&distributorOrderRef={distributorOrderRef}";
            var response = await client.PutAsync(url, null);

            if (response.IsSuccessStatusCode)
            {
                Message = $"Order {orderId} status updated to {newStatus}.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to update order status. {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        public class QuotationRequest { public int RequestID { get; set; } public int OrderID { get; set; } public int ProductID { get; set; } public int NeededQuantity { get; set; } public string? Status { get; set; } public string? ProductName { get; set; } }
        public class Quotation { public int QuotationID { get; set; } public int RequestID { get; set; } public decimal PricePerUnit { get; set; } public int QuantityAvailable { get; set; } public int EstimatedDeliveryDays { get; set; } public DateTime QuotationDate { get; set; } }
        public class DistributorOrder { public int DistributorOrderID { get; set; } public int ProductID { get; set; } public int Quantity { get; set; } public string? Status { get; set; } public string? DistributorOrderRef { get; set; } public DateTime OrderDate { get; set; } public string? ProductName { get; set; } }
        public class Product { public int ProductID { get; set; } public string Name { get; set; } public string Brand { get; set; } }
    }
}
