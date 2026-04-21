using ekart.Models;
using ekart.Repositories;

namespace ekart.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void RegisterUser(UserProfile user)
        {
            // Business logic will come later
            _userRepository.AddUser(user);
        }
    }
}