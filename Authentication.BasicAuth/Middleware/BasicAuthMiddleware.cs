using Authentication.BasicAuth.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.BasicAuth.Middleware
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public BasicAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserService userService)
        {
            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Basic Auth\"";
                context.Response.StatusCode = 401;
                return;
            }

            try
            {
                var authHeaderValue = AuthenticationHeaderValue.Parse(authHeader);
                if (authHeaderValue.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase))
                {
                    var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authHeaderValue.Parameter ?? string.Empty)).Split(':', 2);
                    if (credentials.Length == 2)
                    {
                        var username = credentials[0];
                        var password = credentials[1];

                        var user = userService.Validate(username, password);
                        if (user != null)
                        {
                            await _next(context);
                            return;
                        }
                    }
                }
            }
            catch
            {
                // Invalid credentials format
            }

            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid credentials.");
        }
    }
}
