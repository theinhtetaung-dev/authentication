using Authentication.BasicAuth.Models;

namespace Authentication.BasicAuth.Data
{
    public static class FakeDatabase
    {
        public static List<User> Users = new()
        {
            new User { Username = "admin", Password = "password123" },
            new User { Username = "user1", Password = "password456" }
        };
    }
}
