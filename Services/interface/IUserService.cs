using ekart.Models;
using ekart.DTOs;


namespace ekart.Services
{
    public interface IUserService
    {
        void RegisterUser(CreateUserRequest request);
        List<UserProfile> GetUsers();
    }
}