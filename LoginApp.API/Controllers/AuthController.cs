using Microsoft.AspNetCore.Mvc;
using LoginApp.API.Data;
using LoginApp.API.DTOs;

namespace LoginApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ TEST ENDPOINT
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok("API is reachable");
        }

        // ✅ LOGIN ENDPOINT
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto model)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == model.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            if (user.PasswordHash != model.Password)
                return Unauthorized("Invalid email or password");

            return Ok(new
            {
                message = "Login successful",
                user.Id,
                user.Username,
                user.Email
            });
        }
    }
}
