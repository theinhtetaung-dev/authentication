using Authentication.Bearer_Token.Models;

namespace Authentication.Bearer_Token.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
        bool ValidateToken(string token);
    }
}
