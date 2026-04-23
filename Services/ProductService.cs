using ekart.Models;
using ekart.DTOs;

namespace ekart.Services
{
    public class ProductService
    {
        private static List<Product> _products = new List<Product>();
        private static int _idCounter = 1;

        public void AddProduct(CreateProductRequest request, string userRole)
        {
            // 🔴 Role check
            if (userRole != "Seller" && userRole != "Admin")
            {
                throw new Exception("Only sellers or admins can add products");
            }

            var product = new Product
            {
                Id = _idCounter++,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                SellerEmail = request.SellerEmail
            };

            _products.Add(product);
        }

        public List<Product> GetProducts()
        {
            return _products;
        }
    }
}