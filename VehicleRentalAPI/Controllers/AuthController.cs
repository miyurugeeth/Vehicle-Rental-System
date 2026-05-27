using Microsoft.AspNetCore.Mvc;
using VehicleRentalAPI.Data;
using System.Linq;

namespace VehicleRentalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Note: This is a basic check for our prototype. 
            // In a real production app, we would compare hashed passwords!
            var user = _context.Users.FirstOrDefault(u => 
                u.Username == request.Username && 
                u.PasswordHash == request.Password);

            if (user != null)
            {
                return Ok(new { message = "Login successful", role = user.Role });
            }

            return Unauthorized(new { message = "Invalid username or password" });
        }
    }

    // A small model just to catch the data coming from the HTML form
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}