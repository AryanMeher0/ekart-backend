using Microsoft.AspNetCore.Mvc;
using ekart.Services;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/order")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult PlaceOrder(int userId, string paymentMode)
        {
            var order = _orderService.PlaceOrder(userId, paymentMode);
            return Ok(order);
        }

        [HttpGet]
        public IActionResult GetOrders(int userId)
        {
            var orders = _orderService.GetOrders(userId);
            return Ok(orders);
        }
    }
}