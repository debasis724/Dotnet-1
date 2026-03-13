using Microsoft.AspNetCore.Http.HttpResults;
using OurApi.Models;

namespace OurApi.Repos
{
    public class ProductRepo : IProductRepo
    {
        static List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Samsung s23", Price = 39999.99, Company = "Samsung"},
            new Product { Id = 2, Name = "OnePlus 13R", Price = 43999.99, Company = "OnePlus"},
            new Product { Id = 3, Name = "OnePlus 13", Price = 63999.99, Company = "OnePlus"},
            new Product { Id = 4, Name = "Samsung s24", Price = 49999.99, Company = "Samsung"},
        };
        public async Task Add(Product product)
        {
            products.Add(product);
        }

        public async Task DeleteById(int id)
        {
            var product = products.SingleOrDefault(p => p.Id == id);
            products.Remove(product);
        }

        public async Task<IEnumerable<Product>> GetAll()
        {
            return products;
        }

        public async Task<Product> GetById(int id)
        {
            var product = products.SingleOrDefault(p => p.Id == id);
            return product;  
        }

        public async Task Update(Product product)
        {
            var extpro = products.SingleOrDefault(p => p.Id == product.Id);
            extpro.Name = product.Name;
            extpro.Price = product.Price;
            extpro.Company = product.Company;
        }
    }
}
