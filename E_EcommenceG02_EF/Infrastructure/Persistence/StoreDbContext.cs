using Microsoft.EntityFrameworkCore;
using E.EcommenceG02.Domain;

namespace E.EcommenceG02.Infrastructure.Persistence
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; } = null!;
    }
}
