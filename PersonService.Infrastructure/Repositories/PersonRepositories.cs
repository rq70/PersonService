using Microsoft.EntityFrameworkCore;
using PersonService.Application.Interfaces;
using PersonService.Domain.Entities;
using PersonService.Infrastructure.Context;

namespace PersonService.Infrastructure.Repositories
{
    public class PersonRepositories : IPersonRepository
    {
        private readonly AppDbContext _context;

        public PersonRepositories(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Person person)
        {
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Person person)
        {
            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Person>> GetAllAsync()
        {
            return await _context.Persons.ToListAsync();
        }

        public async Task<Person> GetByIdAsync(Guid id) => await _context.Persons.FindAsync(id);

        public async Task UpdateAsync(Person person)
        {
            _context.Persons.Update(person);
            await _context.SaveChangesAsync();
        }
    }
}
