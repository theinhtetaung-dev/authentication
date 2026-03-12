using Authentication.Custom_Auth.Models;

namespace Authentication.Custom_Auth.Data
{
    public static class FakeDatabase
    {
        public static List<User> Users = new()
        {
            new User { Id = 1, Username = "admin", Password = "password123", Role = "Admin" },
            new User { Id = 2, Username = "user1", Password = "password456", Role = "User" }
        };

        public static List<Product> Products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m },
            new Product { Id = 2, Name = "Smartphone", Price = 499.99m },
            new Product { Id = 3, Name = "Headphones", Price = 149.99m }
        };
    }
}
