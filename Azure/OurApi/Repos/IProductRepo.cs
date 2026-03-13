using OurApi.Models;

namespace OurApi.Repos
{
    public interface IProductRepo
    {
        Task<IEnumerable<Product>> GetAll();
        Task<Product> GetById(int id);
        Task Add(Product Product);
        Task Update(Product Product);
        Task DeleteById(int id);
    }
}
