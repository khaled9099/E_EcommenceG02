using Microsoft.AspNetCore.Mvc;
using E.EcommenceG02.Core.Abstraction;
using E.EcommenceG02.Core.DTOs;

namespace E.EcommenceG02.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orders;
        public OrdersController(IOrderService orders) => _orders = orders;

        [HttpGet("AllOrders")]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetAll()
        {
            var result = await _orders.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderToReturnDto?>> GetById(int id)
        {
            var result = await _orders.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
