using ekart.Models;

namespace ekart.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "Laptop", Category = "Electronics", Price = 50000, Quantity = 10 },
            new Product { ProductId = 2, ProductName = "Phone", Category = "Electronics", Price = 20000, Quantity = 20 }
        };

        public List<Product> GetAllProducts()
        {
            return _products;
        }
    }
}