using ekart.Models;
using ekart.Repositories;
using ekart.DTOs;



namespace ekart.Services
{
    
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // public void RegisterUser(UserProfile user)
        // {
        //     // Business logic will come later
        //     _userRepository.AddUser(user);
        // }
        public void RegisterUser(CreateUserRequest request)
            {
            var user = new UserProfile
            {
                UserName = request.UserName,
                Email = request.Email,
                LoginType = request.LoginType
            };

            _userRepository.AddUser(user);
        }
        public List<UserProfile> GetUsers()
        {
            return _userRepository.GetUsers();
        }
    }
    
}