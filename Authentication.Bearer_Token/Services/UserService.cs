using Authentication.Bearer_Token.Data;
using Authentication.Bearer_Token.Models;

namespace Authentication.Bearer_Token.Services
{
    public class UserService : IUserService
    {
        public User? Authenticate(string username, string password)
        {
            return FakeDatabase.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
        }

        public bool Register(User user)
        {
            if (UserExists(user.Username))
            {
                return false;
            }
            FakeDatabase.AddUser(user);
            return true;
        }

        public bool UserExists(string username)
        {
            return FakeDatabase.Users.Any(x => x.Username == username);
        }
    }
}
