
using CodeTrails.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CodeTrails.CustomMiddlewares
{
	public class CustomRoutingMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomRoutingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, MerAppDbContext _context)
        {
            var languageName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            var SelectedLanguageId = _context.Languages
                .Where(x => x.LangCode == languageName).AsNoTracking()
                .Select(x => x.LanguageId)
                .FirstOrDefault();
            if (!httpContext.Items.TryGetValue("LanguageId", out var asd))
            {
                //TODO: Bu kısmın etraflıca düşümülmesi grekiyor. //MIST
                httpContext.Items.Add("LanguageId", SelectedLanguageId);
                
            }


            await _next(httpContext);
        }
    }
}