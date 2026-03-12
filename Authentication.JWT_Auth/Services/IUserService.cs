using Authentication.JWT_Auth.Models;

namespace Authentication.JWT_Auth.Services
{
    public interface IUserService
    {
        User? Authenticate(string username, string password);
    }
}
