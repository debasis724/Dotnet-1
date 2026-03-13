using FullStackProject.Data;
using FullStackProject.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace FullStackProject.Repos
{
    public class PassportRepo : IPassportRepo
    {
        private readonly PassportsDbContext _context;

        public PassportRepo(PassportsDbContext context)
        {
            _context = context;
        }
        public async Task Add(Passport passport)
        {
            await _context.Passports.AddAsync(passport);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
            var pp = await _context.Passports.FindAsync(id);
            if(pp != null)
            {
                _context.Passports.Remove(pp);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Passport>> GetAll()
        {
            return await _context.Passports.ToListAsync<Passport>();
        }

        public async Task<Passport> GetById(int id)
        {
            
            return await _context.Passports.FindAsync(id);
        }

        public async Task Update(Passport passport)
        {
            _context.Passports.Update(passport);
            await _context.SaveChangesAsync();
        }
    }
}
