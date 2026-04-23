using System.ComponentModel.DataAnnotations;

namespace ekart.DTOs
{
    public class CreateProductRequest
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        [EmailAddress]
        public string SellerEmail { get; set; }
    }
}