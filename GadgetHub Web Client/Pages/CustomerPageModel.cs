using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace GadgetHub_Web_Client.Pages.Customer
{
    public class CustomerPageModel : PageModel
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
            var customerId = Request.Cookies["customerId"];

            if (string.IsNullOrEmpty(jwt) || role != "Customer" || string.IsNullOrEmpty(customerId))
            {
                context.Result = RedirectToPage("/Account/CustomerLogin");
                return;
            }

            var client = _httpClientFactory.CreateClient("GadgetHubApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            try
            {
                var response = await client.GetAsync($"api/Cart/{customerId}"); // Protected Customer API

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // JWT expired or invalid
                    context.Result = RedirectToPage("/Account/CustomerLogin");
                    return;
                }
            }
            catch
            {
                // API unreachable or error – better to logout
                context.Result = RedirectToPage("/Account/CustomerLogin");
                return;
            }

            await next();
        }
    }
}
