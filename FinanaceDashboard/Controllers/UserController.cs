using FinanaceDashboard.Data;
using FinanaceDashboard.DTOs;
using FinanaceDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanaceDashboard.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<IActionResult> GetUsers() =>
            Ok(await _context.Users.Where(u => u.IsActive)
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                }).ToListAsync());
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var u = await _context.Users.FindAsync(id);
            if (u == null) return NotFound(new { error = "User not found." });
            return Ok(new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { error = "Name is required." });
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new { error = "Email is required." });
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return Conflict(new { error = "Email already exists." });
            var valid = new[] { "Viewer", "Analyst", "Admin" };
            if (!valid.Contains(dto.Role))
                return BadRequest(new { error = "Invalid role." });

            var user = new User { Name = dto.Name, Email = dto.Email, Role = dto.Role };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUser), new { id = user.Id },
                new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt
                });
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var u = await _context.Users.FindAsync(id);
            if (u == null) return NotFound(new { error = "User not found." });
            if (dto.Role != null) u.Role = dto.Role;
            if (dto.IsActive.HasValue) u.IsActive = dto.IsActive.Value;
            await _context.SaveChangesAsync();
            return Ok(new { message = "User updated." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var u = await _context.Users.FindAsync(id);
            if (u == null) return NotFound(new { error = "User not found." });
            u.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok(new { message = "User deactivated." });
        }
    }
}
