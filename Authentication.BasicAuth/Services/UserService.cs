using Authentication.BasicAuth.Data;
using Authentication.BasicAuth.Models;

namespace Authentication.BasicAuth.Services
{
    public class UserService : IUserService
    {
        public User? Validate(string username, string password)
        {
            return FakeDatabase.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
        }
    }
}
