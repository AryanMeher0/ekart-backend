using Microsoft.AspNetCore.Mvc;
using ekart.Models;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserProfileController : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Register([FromBody] UserProfile user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(user);
        }
    }
}