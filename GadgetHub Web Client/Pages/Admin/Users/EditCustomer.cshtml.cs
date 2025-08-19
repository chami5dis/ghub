using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class EditCustomerModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public EditCustomerModel(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

        [BindProperty] public string FullName { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string Address { get; set; } = "";
        [BindProperty] public string ContactNumber { get; set; } = "";

        public string? Message { get; set; }
        public string? Error { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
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

                var response = await client.GetAsync($"api/customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
                    if (customer != null)
                    {
                        FullName = customer.FullName ?? "";
                        Email = customer.Email ?? "";
                        Address = customer.Address ?? "";
                        ContactNumber = customer.ContactNumber ?? "";
                    }
                }
                else
                {
                    Error = "Failed to load customer data.";
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to load customer data: {ex.Message}";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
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
                    fullName = FullName,
                    email = Email,
                    address = Address,
                    contactNumber = ContactNumber,
                };

                var response = await client.PutAsJsonAsync($"api/customers/{id}", payload);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Customer updated successfully!";
                    return RedirectToPage("/Admin/Users/Index");
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Error = $"Failed to update customer: {errorMsg}";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to update customer: {ex.Message}";
                return Page();
            }
        }

        public class CustomerDto
        {
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? Address { get; set; }
            public string? ContactNumber { get; set; }
        }
    }
}
