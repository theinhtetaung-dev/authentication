using Authentication.Custom_Auth.Models;

namespace Authentication.Custom_Auth.Services.Auth
{
    public interface IAuthService
    {
        string? Login(LoginModel login);
    }
}
