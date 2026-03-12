using Authentication.JWT_Auth.Services;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Authentication.JWT_Auth.Middleware
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITokenService tokenService)
        {
            // Skip authentication for Auth controller
            if (context.Request.Path.StartsWithSegments("/api/Auth"))
            {
                await _next(context);
                return;
            }

            // Extract Authorization header
            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Authorization header missing.");
                return;
            }

            var token = authHeader.ToString();
            if (token.StartsWith("Bearer "))
            {
                token = token.Substring(7);
            }

            // Validate token
            if (!tokenService.ValidateToken(token))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid or expired token.");
                return;
            }

            await _next(context);
        }
    }
}
