using Authentication.Custom_Auth.Models;

namespace Authentication.Custom_Auth.Services.Product
{
    public interface IProductService
    {
        IEnumerable<Models.Product> GetAll();
        Models.Product? GetById(int id);
        void Add(Models.Product product);
        void Update(Models.Product product);
        void Delete(int id);
    }
}
