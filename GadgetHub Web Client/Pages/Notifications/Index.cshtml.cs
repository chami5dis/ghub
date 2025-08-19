using GadgetHub_Web_Client.Pages.Customer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Notifications
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : CustomerPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<Notification> Notifications { get; set; } = new();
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
                var response = await client.GetAsync($"api/notifications/by-customer/{customerId}");
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Notifications = JsonSerializer.Deserialize<List<Notification>>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Notification>();
                }
                else
                {
                    Error = $"Failed to load notifications. Status: {response.StatusCode}, Response: {responseText}";
                }
            }
            catch (Exception ex)
            {
                Error = $"Error: {ex.Message}";
            }
        }

        public async Task<IActionResult> OnPostMarkReadAsync(int notificationId)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                Error = "Login required.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var response = await client.PutAsync($"api/notifications/{notificationId}/read", null);

            if (response.IsSuccessStatusCode)
            {
                Message = "Notification marked as read.";
            }
            else
            {
                var resp = await response.Content.ReadAsStringAsync();
                Error = $"Failed to mark as read. {resp}";
            }

            await OnGetAsync(); // Refresh notifications
            return Page();
        }

        public class Notification
        {
            public int NotificationID { get; set; }
            public string? Message { get; set; }
            public bool ReadStatus { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}