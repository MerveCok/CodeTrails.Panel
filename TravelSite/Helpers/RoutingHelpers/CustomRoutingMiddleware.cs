using System.Linq;
using System.Threading.Tasks;
using MerApp.Entities;
using Microsoft.AspNetCore.Http;

namespace TravelAsst.Helpers.RoutingHelpers
{
    public class CustomRoutingMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomRoutingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, MerAppDbContext dbContext)
        {
            var seo = dbContext.Seo.FirstOrDefault(x => x.Path == httpContext.Request.Path.Value.ToString());
            if (seo != null)
            {
                var language = dbContext.Languages.FirstOrDefault(x => x.LanguageId == seo.LanguageId);
                httpContext.Items.Add("SeoRecord", seo);
                httpContext.Items.Add("LangCode", language.LangCode);
                httpContext.Items.Add("LanguageId", language.LanguageId);
            }
            await _next(httpContext);
        }
    }
}
