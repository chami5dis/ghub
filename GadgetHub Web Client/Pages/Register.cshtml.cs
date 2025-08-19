using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GadgetHub_Web_Client.Pages
{
    [IgnoreAntiforgeryToken]
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = "";
        [BindProperty]
        public string Password { get; set; } = "";
        [BindProperty]
        public string FullName { get; set; } = "";
        [BindProperty]
        public string Email { get; set; } = "";
        [BindProperty]
        public string Address { get; set; } = "";
        [BindProperty]
        public string ContactNumber { get; set; } = "";

        public string? Message { get; set; }
        public string? Error { get; set; }

        private readonly IHttpClientFactory _httpClientFactory;

        public RegisterModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("GadgetHubApi");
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
                    Message = "Registration successful! You can now log in.";
                    Username = Password = FullName = Email = Address = ContactNumber = "";
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Error = $"Registration failed: {errorMsg}";
                }
            }
            catch (Exception ex)
            {
                Error = $"Registration failed: {ex.Message}";
            }
            return Page();
        }
    }
}