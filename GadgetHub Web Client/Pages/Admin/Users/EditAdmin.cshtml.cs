using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class EditAdminModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public EditAdminModel(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

        [BindProperty] public string FullName { get; set; } = "";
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

                var response = await client.GetAsync($"api/administrators/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var admin = await response.Content.ReadFromJsonAsync<AdminDto>();
                    if (admin != null)
                    {
                        FullName = admin.FullName ?? "";
                        ContactNumber = admin.ContactNumber ?? "";
                        Email = admin.Email ?? "";
                    }
                }
                else
                {
                    Error = "Failed to load administrator data.";
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to load administrator data: {ex.Message}";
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
                    contactNumber = ContactNumber,
                    email = Email
                };

                var response = await client.PutAsJsonAsync($"api/administrators/{id}", payload);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Administrator updated successfully!";
                    return RedirectToPage("/Admin/Users/Index");
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Error = $"Failed to update administrator: {errorMsg}";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to update administrator: {ex.Message}";
                return Page();
            }
        }

        public class AdminDto
        {
            public string? FullName { get; set; }
            public string? ContactNumber { get; set; }
            public string? Email { get; set; }
        }
    }
}
