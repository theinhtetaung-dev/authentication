using Authentication.JWT_Auth.Models;

namespace Authentication.JWT_Auth.Services
{
    public interface ITokenService
    {
        AuthResponse CreateToken(User user);
        bool ValidateToken(string token);
    }
}
