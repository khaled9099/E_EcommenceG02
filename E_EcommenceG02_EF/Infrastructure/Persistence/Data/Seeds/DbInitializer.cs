using System.Linq;
using E.EcommenceG02.Domain;

namespace E.EcommenceG02.Infrastructure.Persistence.Data.Seeds
{
    public static class DbInitializer
    {
        public static void Initialize(StoreDbContext context)
        {
            context.Database.EnsureCreated();
            if (!context.Orders.Any())
            {
                context.Orders.AddRange(
                    new Order { Customer = "Alice", Total = 100m },
                    new Order { Customer = "Bob", Total = 200m }
                );
                context.SaveChanges();
            }
        }
    }
}
