using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Admin.Orders
{
    [IgnoreAntiforgeryToken]
    public class OrdersModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<CustomerOrder> Orders { get; set; } = new();
        public string? Error { get; set; }
        public string? Message { get; set; }

        public OrdersModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            var role = Request.Cookies["userRole"];
            if (string.IsNullOrEmpty(jwt) || role != "Admin")
            {
                Error = "Login required.";
                return;
            }

            try
            {
                var client = _httpClientFactory.CreateClient("GadgetHubApi");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
                var response = await client.GetAsync("api/customerorders");
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Orders = JsonSerializer.Deserialize<List<CustomerOrder>>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerOrder>();
                }
                else
                {
                    Error = $"Failed to load orders. Status: {response.StatusCode}, Response: {responseText}";
                }

                // Load all quotation requests
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

                var qrResp = await client.GetAsync("api/quotationrequests");
                if (qrResp.IsSuccessStatusCode)
                {
                    var qrJson = await qrResp.Content.ReadAsStringAsync();
                    QuotationRequests = JsonSerializer.Deserialize<List<QuotationRequest>>(qrJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<QuotationRequest>();
                }
                else
                {
                    QuotationRequests = new List<QuotationRequest>();
                }
            }
            catch (Exception ex)
            {
                Error = $"Error: {ex.Message}";
            }
        }

        public async Task<IActionResult> OnPostCancelAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                await OnGetAsync();
                return Page();
            }

            // Get Order ID from Query since formaction passes it via query string
            if (!int.TryParse(Request.Query["orderId"], out int orderId))
            {
                Error = "Invalid Order ID.";
                await OnGetAsync();
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            // Reuse ChangeStatusAsync logic by calling the URL for status update
            var url = $"api/customerorders/{orderId}/status?status=Cancelled&estimatedDeliveryDate=";
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                // Reload Orders to get updated data
                await LoadOrdersAsync(jwt);

                var cancelledOrder = Orders.FirstOrDefault(o => o.OrderID == orderId);
                if (cancelledOrder != null)
                {
                    var notificationPayload = new
                    {
                        customerID = cancelledOrder.CustomerID,
                        message = $"Your order (ID: {orderId}) has been cancelled."
                    };

                    var notifyResp = await client.PostAsJsonAsync("api/Notifications", notificationPayload);
                    if (notifyResp.IsSuccessStatusCode)
                    {
                        Message = $"Order ID {orderId} cancelled and notification sent successfully.";
                    }
                    else
                    {
                        var notifyRespText = await notifyResp.Content.ReadAsStringAsync();
                        Error = $"Order cancelled but failed to send notification. {notifyRespText}";
                    }
                }
                else
                {
                    Error = $"Order cancelled but not found to send notification. Tried OrderID: {orderId}";
                }
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to cancel order. Status: {response.StatusCode}, Response: {resp}";
            }

            await OnGetAsync();
            return Page();
        }






        public async Task<IActionResult> OnPostConfirmAsync()
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                await OnGetAsync();
                return Page();
            }

            // Get data from QueryString since you're using formaction with ?orderId & deliveryDate
            if (!int.TryParse(Request.Query["orderId"], out int orderId))
            {
                Error = "Invalid Order ID.";
                await OnGetAsync();
                return Page();
            }

            var deliveryDate = Request.Form["deliveryDate"];
            if (string.IsNullOrWhiteSpace(deliveryDate))
            {
                Error = "Please select an estimated delivery date to confirm the order.";
                await OnGetAsync();
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            // Update Status
            var url = $"api/customerorders/{orderId}/status?status=Confirmed&estimatedDeliveryDate={deliveryDate}";
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                // **Reload Latest Orders List**
                await LoadOrdersAsync(jwt);

                var confirmedOrder = Orders.FirstOrDefault(o => o.OrderID == orderId);
                if (confirmedOrder != null)
                {
                    var notificationPayload = new
                    {
                        customerID = confirmedOrder.CustomerID,
                        message = $"Your order (ID: {orderId}) has been confirmed. Estimated delivery date is {deliveryDate}."
                    };

                    var notifyResp = await client.PostAsJsonAsync("api/Notifications", notificationPayload);

                    if (notifyResp.IsSuccessStatusCode)
                    {
                        Message = $"Order ID {orderId} has been confirmed. Estimated Delivery Date: {deliveryDate}. Notification sent successfully.";
                    }
                    else
                    {
                        var notifRespText = await notifyResp.Content.ReadAsStringAsync();
                        Error = $"Order confirmed but failed to send notification. {notifRespText}";
                    }
                }
                else
                {
                    Error = $"Order confirmed but customer not found to send notification. Tried OrderID: {orderId}";
                }
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to confirm order. Status: {response.StatusCode}, Response: {resp}";
            }

            await OnGetAsync(); // Ensure table is refreshed
            return Page();
        }


        public async Task<IActionResult> OnPostRequestQuotationAsync(int orderId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                await OnGetAsync();
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            // Get order items
            var itemsResp = await client.GetAsync($"api/customerorders/{orderId}/items");
            if (!itemsResp.IsSuccessStatusCode)
            {
                Error = "Failed to get order items.";
                await OnGetAsync();
                return Page();
            }
            var itemsJson = await itemsResp.Content.ReadAsStringAsync();
            var items = JsonSerializer.Deserialize<List<OrderItem>>(itemsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<OrderItem>();

            // Load all quotation requests (refresh, in case new ones were added)
            var qrResp = await client.GetAsync("api/quotationrequests");
            List<QuotationRequest> quotationRequests = new();
            if (qrResp.IsSuccessStatusCode)
            {
                var qrJson = await qrResp.Content.ReadAsStringAsync();
                quotationRequests = JsonSerializer.Deserialize<List<QuotationRequest>>(qrJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<QuotationRequest>();
            }

            // Check if all already exist
            bool allExist = items.All(item =>
                quotationRequests.Any(q =>
                    q.OrderID == orderId &&
                    q.ProductID == item.ProductID &&
                    q.NeededQuantity == item.Quantity
                )
            );

            if (allExist)
            {
                Message = "Quotation request already sent.";
                await OnGetAsync();
                return Page();
            }

            // Otherwise, send requests only for missing ones
            bool allSuccess = true;
            foreach (var item in items)
            {
                bool alreadyRequested = quotationRequests.Any(q =>
                    q.OrderID == orderId &&
                    q.ProductID == item.ProductID &&
                    q.NeededQuantity == item.Quantity
                );
                if (alreadyRequested)
                    continue;

                var reqBody = new
                {
                    orderId,
                    productId = item.ProductID,
                    neededQuantity = item.Quantity,
                    status = "Pending"
                };
                var resp = await client.PostAsJsonAsync("api/quotationrequests", reqBody);
                if (!resp.IsSuccessStatusCode)
                {
                    allSuccess = false;
                }
            }

            Message = allSuccess ? "Quotation requests sent." : "Some quotation requests failed.";
            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int orderId, string newStatus)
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

            // Update Status in API
            var url = $"api/customerorders/{orderId}/status?status={newStatus}&estimatedDeliveryDate=";
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                // Reload Orders List to get latest data
                await LoadOrdersAsync(jwt);

                // Find Order to get CustomerID
                var updatedOrder = Orders.FirstOrDefault(o => o.OrderID == orderId);
                if (updatedOrder != null)
                {
                    // Send Notification to Customer
                    var notificationPayload = new
                    {
                        customerID = updatedOrder.CustomerID,
                        message = $"Your order (ID: {orderId}) status has been updated to {newStatus}."
                    };

                    var notifyResp = await client.PostAsJsonAsync("api/Notifications", notificationPayload);
                    if (notifyResp.IsSuccessStatusCode)
                    {
                        Message = $"Order ID {orderId} status updated to {newStatus}. Notification sent successfully.";
                    }
                    else
                    {
                        var notifyRespText = await notifyResp.Content.ReadAsStringAsync();
                        Error = $"Order status updated but failed to send notification. {notifyRespText}";
                    }
                }
                else
                {
                    Error = $"Order status updated but order not found to send notification. Tried OrderID: {orderId}";
                }
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to update order status. Status: {response.StatusCode}, Response: {resp}";
            }

            await OnGetAsync();
            return Page();
        }

        // Helper Method to Load Orders
        private async Task LoadOrdersAsync(string jwt)
        {
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var response = await client.GetAsync("api/customerorders");
            var responseText = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Orders = JsonSerializer.Deserialize<List<CustomerOrder>>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerOrder>();
            }
            else
            {
                Orders = new List<CustomerOrder>();
            }
        }


        public class CustomerOrder
        {
            public int OrderID { get; set; }
            public int CustomerID { get; set; }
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
            public int Quantity { get; set; }
        }

        public class QuotationRequest
        {
            public int OrderID { get; set; }
            public int ProductID { get; set; }
            public int NeededQuantity { get; set; }
            public string? Status { get; set; }
        }
        public List<QuotationRequest> QuotationRequests { get; set; } = new();
    }
}