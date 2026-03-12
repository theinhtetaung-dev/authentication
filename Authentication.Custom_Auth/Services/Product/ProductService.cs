using Authentication.Custom_Auth.Data;
using Authentication.Custom_Auth.Models;

namespace Authentication.Custom_Auth.Services.Product
{
    public class ProductService : IProductService
    {
        public IEnumerable<Models.Product> GetAll() => FakeDatabase.Products;

        public Models.Product? GetById(int id) => FakeDatabase.Products.FirstOrDefault(p => p.Id == id);

        public void Add(Models.Product product)
        {
            product.Id = FakeDatabase.Products.Any() ? FakeDatabase.Products.Max(p => p.Id) + 1 : 1;
            FakeDatabase.Products.Add(product);
        }

        public void Update(Models.Product product)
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
