using ekart.Models;

namespace ekart.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();
    }
}