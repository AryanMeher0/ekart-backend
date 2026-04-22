using System.ComponentModel.DataAnnotations;

namespace ekart.DTOs
{
    public class CreateUserRequest
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string LoginType { get; set; }
    }
}