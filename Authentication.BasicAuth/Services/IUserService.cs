using Authentication.BasicAuth.Models;

namespace Authentication.BasicAuth.Services
{
    public interface IUserService
    {
        User? Validate(string username, string password);
    }
}
