using System.ComponentModel.DataAnnotations;

namespace ekart.DTOs
{
    public class AddToCartRequest
    {
        [Required]
        public string UserEmail { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}