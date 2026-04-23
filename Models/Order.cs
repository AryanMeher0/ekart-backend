namespace ekart.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal TotalAmount { get; set; }

        public required string OrderStatus { get; set; }

        public required string PaymentMode { get; set; }
    }
}