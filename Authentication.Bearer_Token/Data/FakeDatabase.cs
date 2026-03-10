using System.Collections.Generic;
using Authentication.Bearer_Token.Models;

namespace Authentication.Bearer_Token.Data
{
    public static class FakeDatabase
    {
        public static List<User> Users = new List<User>
        {
            new User { Username = "admin", Password = "admin", Role = "Admin" },
            new User { Username = "user", Password = "user", Role = "User" }
        };

        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m },
            new Product { Id = 2, Name = "Mouse", Price = 19.99m },
            new Product { Id = 3, Name = "Keyboard", Price = 49.99m }
        };

        public static void AddUser(User user)
        {
            Users.Add(user);
        }
    }
}
