using Microsoft.AspNetCore.Mvc;
using ekart.Services;
using ekart.DTOs;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public IActionResult AddProduct(CreateProductRequest request, [FromQuery] string role)
        {
            _productService.AddProduct(request, role);
            return Ok(new { message = "Product added successfully" });
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _productService.GetProducts();
            return Ok(products);
        }
    }
}