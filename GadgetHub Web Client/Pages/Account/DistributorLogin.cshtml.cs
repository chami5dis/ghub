using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace GadgetHub_Web_Client.Pages.Account
{
    [IgnoreAntiforgeryToken]
    public class DistributorLoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = "";
        [BindProperty]
        public string Password { get; set; } = "";

        public string? Error { get; set; }

        private readonly IHttpClientFactory _httpClientFactory;

        public DistributorLoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                Error = "Please enter your username and password.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            var loginData = new { username = Username, password = Password };
            var response = await client.PostAsJsonAsync("api/auth/distributor-login", loginData);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var token = doc.RootElement.GetProperty("token").GetString();
                var distributorId = doc.RootElement.GetProperty("userId").GetString();

                Response.Cookies.Append("jwtToken", token ?? "", new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddDays(1) });
                Response.Cookies.Append("userRole", "Distributor", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(1) });
                Response.Cookies.Append("distributorId", distributorId, new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(1) });

                return RedirectToPage("/Distributor/Dashboard");
            }
            else
            {
                Error = "Invalid username or password.";
            }
            return Page();
        }
    }
}