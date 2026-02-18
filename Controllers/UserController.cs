using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.DTOs;
using MzansiSkillsSeeker.Helpers;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _config;

        public UsersController(AppDbContext context, IPasswordHasher<User> passwordHasher, IConfiguration config)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _config = config;
        }

        // -------------------- Register --------------------
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            // Basic input cleanup
            var email = dto.Email?.Trim().ToLower();
            var role = dto.Role?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required.");

            // Role validation (prevent someone sending "admin")
            if (role != "hire" && role != "jobseeker")
                return BadRequest("Role must be 'hire' or 'jobseeker'.");

            // Email uniqueness check
            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == email))
                return BadRequest("Email already exists.");

            // Create correct user type (polymorphism)
            User user = role == "hire" ? new Hire() : new JobSeeker();

            user.FirstName = dto.FirstName?.Trim() ?? "";
            user.LastName = dto.LastName?.Trim() ?? "";
            user.Email = email!;
            user.Role = role!;
            user.DepartmentId = dto.DepartmentId;

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create token
            var token = JwtHelper.GenerateToken(user, _config);

            var userDto = new UserReadDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role,
                DepartmentId = user.DepartmentId
            };

            return Ok(new AuthResponseDto { Token = token, User = userDto });
        }

        // -------------------- Login --------------------
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            var email = dto.Email?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid email or password.");

            var token = JwtHelper.GenerateToken(user, _config);

            var userDto = new UserReadDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role,
                DepartmentId = user.DepartmentId
            };

            return Ok(new AuthResponseDto { Token = token, User = userDto });
        }

        // -------------------- Get Current User (from token) --------------------
        // This is more useful than GetUser(id) because React can call it after login.
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserReadDto>> Me()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("Invalid token.");

            var user = await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => new UserReadDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Role = u.Role,
                    DepartmentId = u.DepartmentId
                })
                .FirstOrDefaultAsync();

            if (user == null) return NotFound();
            return Ok(user);
        }

        // -------------------- Get User by Id (Admin-only ideally) --------------------
        // Keep it, but protect it later when you have Admin role accounts.
        [HttpGet("{id}")]
        public async Task<ActionResult<UserReadDto>> GetUser(string id)
        {
            if (!Guid.TryParse(id, out _))
                return BadRequest("Invalid user ID format.");

            var user = await _context.Users
                .Where(u => u.UserId == id)
                .Select(u => new UserReadDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Role = u.Role,
                    DepartmentId = u.DepartmentId
                })
                .FirstOrDefaultAsync();

            if (user == null) return NotFound();
            return Ok(user);
        }

        // -------------------- Get All Users (Admin-only) --------------------
        // Uncomment [Authorize(Roles="admin")] once you create admin accounts.
        //[Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<ActionResult<List<UserReadDto>>> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new UserReadDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Role = u.Role,
                    DepartmentId = u.DepartmentId
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}
