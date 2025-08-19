using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Admin.Users
{
    [IgnoreAntiforgeryToken]
    public class UsersModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<AdminUser> Admins { get; set; } = new();
        public List<DistributorUser> Distributors { get; set; } = new();
        public List<CustomerUser> Customers { get; set; } = new();
        public string? Error { get; set; }
        public string? Success { get; set; }

        public UsersModel(IHttpClientFactory httpClientFactory)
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

            // Admins
            var aResp = await client.GetAsync("api/administrators");
            if (aResp.IsSuccessStatusCode)
            {
                var aJson = await aResp.Content.ReadAsStringAsync();
                Admins = JsonSerializer.Deserialize<List<AdminUser>>(aJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<AdminUser>();
            }
            // Distributors
            var dResp = await client.GetAsync("api/distributors");
            if (dResp.IsSuccessStatusCode)
            {
                var dJson = await dResp.Content.ReadAsStringAsync();
                Distributors = JsonSerializer.Deserialize<List<DistributorUser>>(dJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DistributorUser>();
            }
            // Customers
            var cResp = await client.GetAsync("api/customers");
            if (cResp.IsSuccessStatusCode)
            {
                var cJson = await cResp.Content.ReadAsStringAsync();
                Customers = JsonSerializer.Deserialize<List<CustomerUser>>(cJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerUser>();
            }
        }

        // Delete Admin
        public async Task<IActionResult> OnPostDeleteAdminAsync(int adminID)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                TempData["Error"] = "Login required.";
                await OnGetAsync();
                return Page();
            }
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
            var resp = await client.DeleteAsync($"api/administrators/{adminID}");
            if (!resp.IsSuccessStatusCode)
                TempData["Error"] = "Failed to delete admin.";
            else
                TempData["Success"] = "Admin deleted successfully!";
            await OnGetAsync();
            return Page();
        }

        // Delete Distributor
        public async Task<IActionResult> OnPostDeleteDistributorAsync(int distributorID)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                TempData["Error"] = "Login required.";
                await OnGetAsync();
                return Page();
            }
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
            var resp = await client.DeleteAsync($"api/distributors/{distributorID}");
            if (!resp.IsSuccessStatusCode)
                TempData["Error"] = "Failed to delete distributor.";
            else
                TempData["Success"] = "Distributor deleted successfully!";
            await OnGetAsync();
            return Page();
        }

        // Delete Customer
        public async Task<IActionResult> OnPostDeleteCustomerAsync(int customerID)
        {
            var jwt = Request.Cookies["jwtToken"];
            if (string.IsNullOrEmpty(jwt))
            {
                TempData["Error"] = "Login required.";
                await OnGetAsync();
                return Page();
            }
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
            var resp = await client.DeleteAsync($"api/customers/{customerID}");
            if (!resp.IsSuccessStatusCode)
                TempData["Error"] = "Failed to delete customer.";
            else
                TempData["Success"] = "Customer deleted successfully!";
            await OnGetAsync();
            return Page();
        }

        // Data classes
        public class AdminUser
        {
            public int AdminID { get; set; }
            public string? Username { get; set; }
            public string? FullName { get; set; }
            public string? ContactNumber { get; set; }
            public string? Email { get; set; }
        }
        public class DistributorUser
        {
            public int DistributorID { get; set; }
            public string? Username { get; set; }
            public string? CompanyName { get; set; }
            public string? ContactNumber { get; set; }
            public string? Email { get; set; }
        }
        public class CustomerUser
        {
            public int CustomerID { get; set; }
            public string? Username { get; set; }
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? Address { get; set; }
            public string? ContactNumber { get; set; }
        }
    }
}
