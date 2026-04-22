namespace ekart.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public required string ProductName { get; set; }

        public required string Category { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}