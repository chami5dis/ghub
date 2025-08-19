using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class QuotationsModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<Quotation> Quotations { get; set; } = new();
        public List<QuotationRequest> QuotationRequests { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Distributor> Distributors { get; set; } = new();
        public List<CustomerOrder> CustomerOrders { get; set; } = new();
        public List<DistributorOrder> DistributorOrders { get; set; } = new();

        public string? Error { get; set; }
        public string? Success { get; set; }
        public int? ConfirmOrderId { get; set; }
        public string? ConfirmOrderError { get; set; }

        public QuotationsModel(IHttpClientFactory httpClientFactory)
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

            var qrResp = await client.GetAsync("api/quotationrequests");
            if (qrResp.IsSuccessStatusCode)
            {
                var qrJson = await qrResp.Content.ReadAsStringAsync();
                QuotationRequests = JsonSerializer.Deserialize<List<QuotationRequest>>(qrJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<QuotationRequest>();
            }

            var qResp = await client.GetAsync("api/quotations");
            if (qResp.IsSuccessStatusCode)
            {
                var qJson = await qResp.Content.ReadAsStringAsync();
                Quotations = JsonSerializer.Deserialize<List<Quotation>>(qJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Quotation>();
            }

            var prodResp = await client.GetAsync("api/products");
            if (prodResp.IsSuccessStatusCode)
            {
                var prodJson = await prodResp.Content.ReadAsStringAsync();
                Products = JsonSerializer.Deserialize<List<Product>>(prodJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Product>();
            }

            var distResp = await client.GetAsync("api/distributors");
            if (distResp.IsSuccessStatusCode)
            {
                var distJson = await distResp.Content.ReadAsStringAsync();
                Distributors = JsonSerializer.Deserialize<List<Distributor>>(distJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Distributor>();
            }

            var coResp = await client.GetAsync("api/customerorders");
            if (coResp.IsSuccessStatusCode)
            {
                var coJson = await coResp.Content.ReadAsStringAsync();
                CustomerOrders = JsonSerializer.Deserialize<List<CustomerOrder>>(coJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerOrder>();
            }

            var doResp = await client.GetAsync("api/distributororders");
            if (doResp.IsSuccessStatusCode)
            {
                var doJson = await doResp.Content.ReadAsStringAsync();
                DistributorOrders = JsonSerializer.Deserialize<List<DistributorOrder>>(doJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DistributorOrder>();
            }
        }

        public async Task<IActionResult> OnPostPlaceOrderAsync(int quotationId, int distributorId, int productId, int quantity, int customerOrderId)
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

            var orderBody = new
            {
                quotationId = quotationId,
                distributorId = distributorId,
                productId = productId,
                quantity = quantity,
                customerOrderId = customerOrderId,
                orderDate = DateTime.UtcNow,
                status = "Pending",
                distributorOrderRef = ""
            };

            var resp = await client.PostAsJsonAsync("api/distributororders", orderBody);
            if (resp.IsSuccessStatusCode)
            {
                Success = "Order placed to distributor.";
            }
            else
            {
                var respText = await resp.Content.ReadAsStringAsync();
                Error = $"Failed to place order. Status: {resp.StatusCode}, Response: {respText}";
            }

            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostConfirmCustomerOrderAsync(int orderId, string estimatedDeliveryDate)
        {
            ConfirmOrderId = orderId;
            if (string.IsNullOrWhiteSpace(estimatedDeliveryDate))
            {
                ConfirmOrderError = "Please enter an estimated delivery date.";
                await OnGetAsync();
                return Page();
            }

            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                await OnGetAsync();
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var url = $"api/customerorders/{orderId}/status?status=Confirmed&estimatedDeliveryDate={estimatedDeliveryDate}";
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                Success = $"Order ID {orderId} has been confirmed. Estimated Delivery Date: {estimatedDeliveryDate}";

                // Reload the customer orders to get updated data
                var coResp = await client.GetAsync("api/customerorders");
                if (coResp.IsSuccessStatusCode)
                {
                    var coJson = await coResp.Content.ReadAsStringAsync();
                    CustomerOrders = JsonSerializer.Deserialize<List<CustomerOrder>>(coJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerOrder>();
                }
                else
                {
                    Error = "Order confirmed, but failed to reload customer orders for notification.";
                    await OnGetAsync();
                    return Page();
                }

                var foundOrder = CustomerOrders.FirstOrDefault(o => o.OrderID == orderId);

                if (foundOrder == null)
                {
                    Error = $"Order confirmed but customer not found to send notification. Tried OrderID: {orderId}";
                }
                else
                {
                    var notificationPayload = new
                    {
                        customerID = foundOrder.CustomerID,
                        message = $"Your order (ID: {orderId}) has been confirmed. Estimated delivery date is {estimatedDeliveryDate}."
                    };

                    var notifyResp = await client.PostAsJsonAsync("api/Notifications", notificationPayload);
                    var notifRespContent = await notifyResp.Content.ReadAsStringAsync();

                    if (!notifyResp.IsSuccessStatusCode)
                    {
                        Error = $"Order confirmed but failed to send notification. {notifRespContent}";
                    }
                    else
                    {
                        Success += " Notification sent successfully.";
                    }
                }
            }
            else
            {
                Error = $"Failed to confirm order. Status code: {response.StatusCode}";
            }


            await OnGetAsync();
                return Page();
            }
        }

        public class Quotation
        {
            public int QuotationID { get; set; }
            public int RequestID { get; set; }
            public int DistributorID { get; set; }
            public decimal PricePerUnit { get; set; }
            public int QuantityAvailable { get; set; }
            public int EstimatedDeliveryDays { get; set; }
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

        public class Distributor
        {
            public int DistributorID { get; set; }
            public string? Username { get; set; }
            public string? CompanyName { get; set; }
        }

        public class CustomerOrder
        {
            public int OrderID { get; set; }
            public int CustomerID { get; set; }
            public string? Status { get; set; }
        }

        public class DistributorOrder
        {
            public int DistributorOrderID { get; set; }
            public int QuotationID { get; set; }
            public int DistributorID { get; set; }
            public int ProductID { get; set; }
            public int Quantity { get; set; }
            public int CustomerOrderID { get; set; }
            public string? Status { get; set; }
        }

        public class OrderProductDetail
        {
            public int ProductID { get; set; }
            public int Quantity { get; set; }
            public decimal PricePerUnit { get; set; }
        }

    public class NotificationPayload
    {
        public int customerID { get; set; }
        public string message { get; set; }
    }

}
