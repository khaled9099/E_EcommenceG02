using System.Collections.Generic;
using System.Threading.Tasks;
using E.EcommenceG02.Core.DTOs;

namespace E.EcommenceG02.Core.Abstraction
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderToReturnDto>> GetAllAsync();
        Task<OrderToReturnDto?> GetByIdAsync(int id);
    }
}
