using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class AdminPageModel : PageModel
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

        if (string.IsNullOrEmpty(jwt) || role != "Admin")
        {
            context.Result = RedirectToPage("/Account/AdminLogin");
            return;
        }

        var client = _httpClientFactory.CreateClient("GadgetHubApi");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

        var response = await client.GetAsync("api/customers");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            context.Result = RedirectToPage("/Account/AdminLogin");
            return;
        }

        await next();
    }
}
