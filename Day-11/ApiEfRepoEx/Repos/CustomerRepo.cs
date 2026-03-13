using ApiEfRepoEx.Data;
using ApiEfRepoEx.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEfRepoEx.Repos
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly CustomerDbContext _context;
        public CustomerRepo(CustomerDbContext context)
        {
            _context = context;
        }
        public async Task Add(Customers customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        public async Task DeleteById(int id)
        {
            Customers customer = await _context.Customers.FindAsync(id);
            if(customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Customers>> GetAll()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customers> GetById(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task Update(Customers customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }
    }
}
