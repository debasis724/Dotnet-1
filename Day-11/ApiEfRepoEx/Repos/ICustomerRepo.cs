using ApiEfRepoEx.Models;
namespace ApiEfRepoEx.Repos
{
    public interface ICustomerRepo
    {
        Task<IEnumerable<Customers>> GetAll();
        Task<Customers> GetById(int Id);
        Task Add(Customers customer);
        Task Update(Customers customer);
        Task DeleteById(int Id);

    }
}
