namespace ekart.Models
{
    public class UserProfile
    {
        public int UserId { get; set; }   // PK

        public string UserName { get; set; }

        public string Email { get; set; }

        public string LoginType { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime ModifiedOn { get; set; }
    }
}