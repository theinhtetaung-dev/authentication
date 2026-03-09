using System.Collections.Generic;
using Authentication.API_KEY.Models;

namespace Authentication.API_KEY.Data
{
    public static class FakeDatabase
    {
        public static List<string> ApiKeys = new List<string>
        {
            "my-secret-api-key-1",
            "my-secret-api-key-2"
        };

        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m },
            new Product { Id = 2, Name = "Mouse", Price = 19.99m },
            new Product { Id = 3, Name = "Keyboard", Price = 49.99m }
        };
    }
}
