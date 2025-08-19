using Microsoft.AspNetCore.Mvc.RazorPages;
using GadgetHub_Web_Client.Models;
using System.Net.Http.Json;

namespace GadgetHub_Web_Client.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<Product> AllProducts { get; set; } = new();
        public List<Product> Products { get; set; } = new();

        public int pageNo { get; set; }
        public int pageSize { get; set; }
        public int TotalPages { get; set; }

        public string Search { get; set; } = "";

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync(int? pageNo, int? pageSize, string? search)
        {
            this.pageNo = pageNo ?? 1;
            this.pageSize = pageSize ?? 10;
            string searchTerm = search?.Trim() ?? "";

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            var response = await client.GetFromJsonAsync<List<Product>>("api/products");
            if (response != null)
            {
                AllProducts = response;

                // Filter by search term (case-insensitive, on Name or Brand)
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    AllProducts = AllProducts
                        .Where(p => (p.Name != null && p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                                 || (p.Brand != null && p.Brand.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }

                TotalPages = (int)Math.Ceiling(AllProducts.Count / (double)this.pageSize);

                if (this.pageNo < 1) this.pageNo = 1;
                if (this.pageNo > TotalPages) this.pageNo = TotalPages;

                Products = AllProducts.Skip((this.pageNo - 1) * this.pageSize).Take(this.pageSize).ToList();
            }
            this.Search = searchTerm;
        }
    }
}