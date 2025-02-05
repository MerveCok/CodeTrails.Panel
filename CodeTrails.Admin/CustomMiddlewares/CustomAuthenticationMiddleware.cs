using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.CustomMiddlewares
{
    public class CustomAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            string authHeader = context.Request.Headers["Authorization"];

            //basic bWVobWV0OjEyMzQ1Ng==
            //ikinci parça Base64 formatında.
            //decrypt edilince mehmet:123456
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("basic", StringComparison.OrdinalIgnoreCase))
            {
                var token = authHeader.Substring(6).Trim();
                var credentialString = Encoding.UTF8.GetString(Convert.FromBase64String(token));
                var credentials = credentialString.Split(":");
                var userName = credentials[0];
                var password = credentials[1];

                if (userName == "Merve" && password == "123456")
                {
                    var claims = new[]
                    {
                        new Claim("name", userName),
                        new Claim(ClaimTypes.Role, "Administrator"),
                    };

                    var identity = new ClaimsIdentity(claims, "Basic");
                    context.User = new ClaimsPrincipal(identity);
                }
                else
                {
                    context.Response.StatusCode = 401;
                }
            }

            await _next(context);
        }
    }
}
