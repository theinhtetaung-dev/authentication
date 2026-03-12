using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Authentication.Custom_Auth.Data;
using Authentication.Custom_Auth.Models;

namespace Authentication.Custom_Auth.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        public AuthService(IConfiguration config)
        {
            _config = config;
        }

        public string? Login(LoginModel login)
        {
            var user = FakeDatabase.Users.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
            if (user == null) return null;

            return CreateCustomToken(user);
        }

        private string CreateCustomToken(User user)
        {
            var header = new { alg = "HS256", typ = "Custom" };
            var payload = new
            {
                id = user.Id,
                username = user.Username,
                role = user.Role,
                exp = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
                iss = _config["Jwt:Issuer"],
                aud = _config["Jwt:Audience"]
            };

            string headerBase64 = Base64UrlEncode(JsonSerializer.Serialize(header));
            string payloadBase64 = Base64UrlEncode(JsonSerializer.Serialize(payload));

            string dataToSign = $"{headerBase64}.{payloadBase64}";
            string signature = CalculateHmac(dataToSign);

            return $"{dataToSign}.{signature}";
        }

        private string CalculateHmac(string data)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            using var hmac = new HMACSHA256(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Base64UrlEncode(hash);
        }

        private string Base64UrlEncode(string input) => Base64UrlEncode(Encoding.UTF8.GetBytes(input));

        private string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Split('=')[0] // Remove padding
                .Replace('+', '-') // Replace characters for URL safety
                .Replace('/', '_');
        }
    }
}
