using Microsoft.AspNetCore.Builder;

namespace CodeTrails.CustomMiddlewares
{
	public static class CustomRoutingMiddlewareExtension
    {
        public static IApplicationBuilder UseCustomRoutingMiddleware(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CustomRoutingMiddleware>();
        }
    }
}