using MedicalFilesAPI.Data;
using MedicalFilesAPI.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalFilesAPI.Controllers
{
   
        [Route("api/[controller]")]
        [ApiController]
        public class UserController : ControllerBase
        {
            private readonly AppDbContext _context;

            public UserController(AppDbContext context)
            {
                _context = context;
            }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            // FIX: Force ID to 0 so the Database generates it automatically
            user.Id = 0;

            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                return BadRequest("Email already exists");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Registration Successful", User = user });
        }

        // POST: api/user/login (Simple check for demo)
        [HttpPost("login")]
            public async Task<IActionResult> Login([FromBody] LoginRequest login)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == login.Email && u.Password == login.Password);
                if (user == null) return Unauthorized("Invalid credentials");
                return Ok(new { Message = "Login Successful", User = user });
            }

            // PUT: api/user/update
            [HttpPut("update")]
            public async Task<IActionResult> UpdateProfile(User user)
            {
                var existingUser = await _context.Users.FindAsync(user.Id);
                if (existingUser == null) return NotFound();

                existingUser.FullName = user.FullName;
                existingUser.Phone = user.Phone;
                existingUser.Gender = user.Gender;

                // If image is handled separately, handle logic here.

                await _context.SaveChangesAsync();
                return Ok(existingUser);
            }
        }

    public class LoginRequest { public string Email { get; set; } public string Password { get; set; } }

}
    

