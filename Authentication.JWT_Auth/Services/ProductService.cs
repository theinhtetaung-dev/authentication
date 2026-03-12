using Authentication.JWT_Auth.Data;
using Authentication.JWT_Auth.Models;

namespace Authentication.JWT_Auth.Services
{
    public class ProductService : IProductService
    {
        public IEnumerable<Product> GetAll() => FakeDatabase.Products;

        public Product? GetById(int id) => FakeDatabase.Products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = FakeDatabase.Products.Any() ? FakeDatabase.Products.Max(p => p.Id) + 1 : 1;
            FakeDatabase.Products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
            }
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null)
            {
                FakeDatabase.Products.Remove(product);
            }
        }
    }
}
