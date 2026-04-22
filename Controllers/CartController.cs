using Microsoft.AspNetCore.Mvc;
using ekart.Services;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("add")]
        public IActionResult AddToCart(int userId, int productId, int quantity)
        {
            var cart = _cartService.AddToCart(userId, productId, quantity);
            return Ok(cart);
        }

        [HttpDelete("remove")]
        public IActionResult RemoveFromCart(int userId, int productId)
        {
            var cart = _cartService.RemoveFromCart(userId, productId);
            return Ok(cart);
        }
    }
}