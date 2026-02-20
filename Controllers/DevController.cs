using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/dev")]
    public class DevController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public DevController(AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin()
        {
            if (await _context.Users.AnyAsync(u => EF.Property<string>(u, "Role") == "admin"))
                return BadRequest("Admin already exists.");

            // Create a default department if none exists
            var department = await _context.Departments.FirstOrDefaultAsync();
            if (department == null)
            {
                department = new Department { Name = "General" };
                _context.Departments.Add(department);
                await _context.SaveChangesAsync();
            }

            var admin = new Admin
            {
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@mzansi.com",
                DepartmentId = department.Id,
                IsActive = true
            };

            admin.PasswordHash = _passwordHasher.HashPassword(admin, "Admin123!");

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();

            return Ok("Admin created. Email: admin@mzansi.com | Password: Admin123!");
        }
    }
}

