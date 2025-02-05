using Microsoft.AspNetCore.Builder;

namespace TravelAsst.Helpers.RoutingHelpers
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
