using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class EditDistributorModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public EditDistributorModel(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

        [BindProperty] public string CompanyName { get; set; } = "";
        [BindProperty] public string ContactNumber { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";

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

                var response = await client.GetAsync($"api/distributors/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var distributor = await response.Content.ReadFromJsonAsync<DistributorDto>();
                    if (distributor != null)
                    {
                        CompanyName = distributor.CompanyName ?? "";
                        ContactNumber = distributor.ContactNumber ?? "";
                        Email = distributor.Email ?? "";
                    }
                }
                else
                {
                    Error = "Failed to load distributor data.";
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to load distributor data: {ex.Message}";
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
                    companyName = CompanyName,
                    contactNumber = ContactNumber,
                    email = Email
                };

                var response = await client.PutAsJsonAsync($"api/distributors/{id}", payload);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Distributor updated successfully!";
                    return RedirectToPage("/Admin/Users/Index");
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Error = $"Failed to update distributor: {errorMsg}";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to update distributor: {ex.Message}";
                return Page();
            }
        }

        public class DistributorDto
        {
            public string? CompanyName { get; set; }
            public string? ContactNumber { get; set; }
            public string? Email { get; set; }
        }
    }
}
