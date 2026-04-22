namespace ekart.Models
{
    public class UserProfile
{
    public int Id { get; set; }

    public required string UserName { get; set; }
    public required string Email { get; set; }
    public required string LoginType { get; set; }
}   
}