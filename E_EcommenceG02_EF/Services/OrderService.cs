using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using E.EcommenceG02.Core.Abstraction;
using E.EcommenceG02.Core.DTOs;
using E.EcommenceG02.Infrastructure.Persistence;

namespace E.EcommenceG02.Services
{
    public class OrderService : IOrderService
    {
        private readonly StoreDbContext _db;
        public OrderService(StoreDbContext db) => _db = db;

        public async Task<IEnumerable<OrderToReturnDto>> GetAllAsync()
        {
            var orders = _db.Orders.ToList();
            
            var result = orders.Select(o => new OrderToReturnDto { Id = o.Id, Customer = o.Customer, Total = o.Total });
            return await Task.FromResult(result);
        }

        public async Task<OrderToReturnDto?> GetByIdAsync(int id)
        {
            var o = _db.Orders.Find(id);
            if (o == null) return null;
            return await Task.FromResult(new OrderToReturnDto { Id = o.Id, Customer = o.Customer, Total = o.Total });
        }
    }
}
