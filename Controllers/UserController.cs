using Microsoft.AspNetCore.Mvc;
using ekart.Models;
using ekart.Services;
using ekart.DTOs;
using System.Linq;
using ekart.Validators;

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
            // 🔹 Step 1: Validate
            var errors = CreateUserRequestValidator.Validate(request);

            if (errors.Any())
            {
                return BadRequest(new { Errors = errors });
            }

            // 🔹 Step 2: Call service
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