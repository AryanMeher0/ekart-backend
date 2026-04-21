using Microsoft.AspNetCore.Mvc;
using ekart.Models;
using ekart.Services;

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
        public IActionResult Register(UserProfile user)
        {
            _userService.RegisterUser(user);
            return Ok(new { message = "User registered successfully" });
        }
    }
}