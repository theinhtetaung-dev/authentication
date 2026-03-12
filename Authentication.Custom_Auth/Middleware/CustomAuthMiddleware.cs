using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Authentication.Custom_Auth.Services.Auth;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Authentication.Custom_Auth.Middleware
{
    public class CustomAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IConfiguration config)
        {
            // Skip for login
            if (context.Request.Path.StartsWithSegments("/api/Auth"))
            {
                await _next(context);
                return;
            }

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

            if (ValidateToken(token, config, out var claims))
            {
                // Optionally attach claims to context for use in controllers
                context.Items["User"] = claims;
                await _next(context);
            }
            else
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid or expired token.");
            }
        }

        private bool ValidateToken(string token, IConfiguration config, out Dictionary<string, object>? claims)
        {
            claims = null;
            var parts = token.Split('.');
            if (parts.Length != 3) return false;

            string headerBase64 = parts[0];
            string payloadBase64 = parts[1];
            string signature = parts[2];

            // Verify Signature
            string dataToSign = $"{headerBase64}.{payloadBase64}";
            string calculatedSignature = CalculateHmac(dataToSign, config["Jwt:Key"]!);

            if (signature != calculatedSignature) return false;

            // Decode and Check Expiration
            try
            {
                string payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(payloadBase64));
                claims = JsonSerializer.Deserialize<Dictionary<string, object>>(payloadJson);

                if (claims != null && claims.TryGetValue("exp", out var expObj))
                {
                    var exp = (long)((JsonElement)expObj).GetInt64();
                    if (DateTimeOffset.FromUnixTimeSeconds(exp) < DateTimeOffset.UtcNow)
                    {
                        return false;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string CalculateHmac(string data, string secret)
        {
            var key = Encoding.UTF8.GetBytes(secret);
            using var hmac = new HMACSHA256(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Base64UrlEncode(hash);
        }

        private string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Split('=')[0]
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private byte[] Base64UrlDecode(string input)
        {
            string s = input.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4)
            {
                case 2: s += "=="; break;
                case 3: s += "="; break;
            }
            return Convert.FromBase64String(s);
        }
    }
}
