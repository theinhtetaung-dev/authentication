using Authentication.JWT_Auth.Data;
using Authentication.JWT_Auth.Models;

namespace Authentication.JWT_Auth.Services
{
    public class UserService : IUserService
    {
        public User? Authenticate(string username, string password)
        {
            return FakeDatabase.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }
    }
}
