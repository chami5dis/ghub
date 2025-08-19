using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace GadgetHub_Web_Client.Pages.Distributor
{
    public class DistributorPageModel : PageModel
    {
        protected IHttpClientFactory? _httpClientFactory;

        public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            if (_httpClientFactory == null)
            {
                _httpClientFactory = context.HttpContext.RequestServices.GetService<IHttpClientFactory>();
            }

            var jwt = Request.Cookies["jwtToken"];
            var role = Request.Cookies["userRole"];
            var distributorId = Request.Cookies["distributorId"];

            if (string.IsNullOrEmpty(jwt) || role != "Distributor" || string.IsNullOrEmpty(distributorId))
            {
                context.Result = RedirectToPage("/Account/DistributorLogin");
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            try
            {
                var response = await client.GetAsync($"api/Distributors/{distributorId}"); // Protected Distributor API

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // JWT expired or invalid
                    context.Result = RedirectToPage("/Account/DistributorLogin");
                    return;
                }
            }
            catch
            {
                // API unreachable or error – safer to logout
                context.Result = RedirectToPage("/Account/DistributorLogin");
                return;
            }

            await next();
        }
    }
}
