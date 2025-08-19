using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GadgetHub_Web_Client.Models;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public Product? Product { get; set; }

        public DetailsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            Product = await client.GetFromJsonAsync<Product>($"api/products/{id}");

            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}