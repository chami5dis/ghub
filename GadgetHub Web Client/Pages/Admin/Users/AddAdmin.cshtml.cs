using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Admin
{
    [IgnoreAntiforgeryToken]
    public class AddAdminModel : AdminPageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public AddAdminModel(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

        [BindProperty] public string Username { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        [BindProperty] public string FullName { get; set; } = "";
        [BindProperty] public string ContactNumber { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";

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
                    contactNumber = ContactNumber,
                    email = Email
                };

                var response = await client.PostAsJsonAsync("api/administrators", payload);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Administrator added successfully!";
                    return RedirectToPage("/Admin/Users/Index");
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Error = $"Failed to add administrator: {errorMsg}";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Error = $"Failed to add administrator: {ex.Message}";
                return Page();
            }
        }
    }
}
