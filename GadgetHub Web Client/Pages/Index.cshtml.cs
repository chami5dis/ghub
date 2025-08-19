using Microsoft.AspNetCore.Mvc.RazorPages;
using GadgetHub_Web_Client.Models;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<Product> Products { get; set; } = new();

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("GadgetHubApi");
                var response = await client.GetFromJsonAsync<List<Product>>("api/products");
                if (response != null)
                {
                    Products = response.Take(4).ToList();
                }
            }
            catch
            {
                // Handle error or leave empty for now
            }
        }
    }
}