using Microsoft.AspNetCore.Mvc;
using ekart.Models;
using ekart.Services;
using ekart.DTOs;


namespace ekart.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register(CreateUserRequest request)
        {
            _userService.RegisterUser(request);
            return Ok(new { message = "User registered successfully" });
        }
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userService.GetUsers();
            return Ok(users);
        }
    }
}