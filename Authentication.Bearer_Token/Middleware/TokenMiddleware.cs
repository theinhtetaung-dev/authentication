using Authentication.Bearer_Token.Services;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Authentication.Bearer_Token.Middleware
{
    public class TokenMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITokenService tokenService)
        {
            // Skip authentication for Auth controller (Login/Register)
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
            //Token ကို ဖြတ်ထုတ်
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
