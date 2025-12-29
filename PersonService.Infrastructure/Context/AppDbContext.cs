using Microsoft.EntityFrameworkCore;
using PersonService.Domain.Entities;

namespace PersonService.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Person> Persons => Set<Person>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
