using APILibrary.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APILibrary.Domain.Context
{
    public class SQLContext : DbContext
    {
        public SQLContext(DbContextOptions<SQLContext> options) : base(options) { }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Book> Books{ get; set; }
    }
}
