using ekart.Models;
using ekart.Repositories;

namespace ekart.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public Cart AddToCart(int userId, int productId, int quantity)
        {
            var cart = _cartRepository.GetCart(userId);

            var product = _productRepository.GetAllProducts()
                .FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
                throw new Exception("Product not found");

            var existingItem = cart.Items
                .FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            // 🔥 Recalculate total
            cart.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);

            _cartRepository.SaveCart(cart);

            return cart;
        }

        public Cart RemoveFromCart(int userId, int productId)
        {
            var cart = _cartRepository.GetCart(userId);

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                cart.Items.Remove(item);
            }

            // 🔥 Recalculate total
            cart.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);

            return cart;
        }
    }
}