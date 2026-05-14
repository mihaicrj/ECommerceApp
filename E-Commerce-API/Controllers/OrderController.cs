using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest orderRequest)
        {
            var result = await _orderService.CreateOrderAsync(orderRequest);
            if (result)
            {
                return Ok(new { message = "Order created successfully." });
            }
            return BadRequest(new { message = "Failed to create order." });
        }
    }
}
