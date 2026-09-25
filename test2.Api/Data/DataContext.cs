using Microsoft.EntityFrameworkCore;
using test2.Api.Entities;

namespace test2.Api.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
    }
}
