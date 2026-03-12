using Authentication.Bearer_Token.Models;

namespace Authentication.Bearer_Token.Services
{
    public interface IUserService
    {
        User? Authenticate(string username, string password);
        bool Register(User user);
        bool UserExists(string username);
    }
}
