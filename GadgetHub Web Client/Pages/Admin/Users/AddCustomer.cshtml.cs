using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class AddCustomerModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public AddCustomerModel(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

        [BindProperty] public string Username { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        [BindProperty] public string FullName { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string Address { get; set; } = "";
        [BindProperty] public string ContactNumber { get; set; } = "";

        public string? Message { get; set; }
        public string? Error { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var jwt = Request.Cookies["jwtToken"];
                if (string.IsNullOrEmpty(jwt))
                {
                    Error = "Login required.";
                    return RedirectToPage("/Account/AdminLogin");
                }

                var client = _httpClientFactory.CreateClient("GadgetHubApi");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

                var payload = new
                {
                    username = Username,
                    password = Password,
                    fullName = FullName,
                    email = Email,
                    address = Address,
                    contactNumber = ContactNumber
                };
                var response = await client.PostAsJsonAsync("api/customers", payload);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Customer added successfully!";
                    return RedirectToPage("/Admin/Users/Index");
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Error = $"Failed to add customer: {errorMsg}";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to add customer: {ex.Message}";
                return Page();
            }
        }
    }
}