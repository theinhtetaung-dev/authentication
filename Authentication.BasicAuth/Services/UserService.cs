using Authentication.BasicAuth.Models;

namespace Authentication.BasicAuth.Services
{
    public class UserService
    {
        private List<User> users = new()
        {
            new User { Username = "admin", Password = "1234" }
        };

        public User Validate(string username, string password)
        {
            return users.FirstOrDefault(x =>
                x.Username == username && x.Password == password)!;
        }
    }
}
