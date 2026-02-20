using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.DTOs;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/departments (public)
        [HttpGet]
        public async Task<ActionResult<List<DepartmentReadDto>>> GetAll()
        {
            var departments = await _context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new DepartmentReadDto
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .ToListAsync();

            return Ok(departments);
        }

        // ✅ GET: api/departments/5 (public)
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DepartmentReadDto>> GetById(int id)
        {
            var department = await _context.Departments
                .Where(d => d.Id == id)
                .Select(d => new DepartmentReadDto
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .FirstOrDefaultAsync();

            if (department == null) return NotFound();
            return Ok(department);
        }

        // ✅ POST: api/departments (admin)
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentCreateDto dto)
        {
            var name = dto.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Department name is required.");

            var exists = await _context.Departments
                .AnyAsync(d => d.Name.ToLower() == name.ToLower());

            if (exists)
                return BadRequest("Department already exists.");

            var department = new Department { Name = name };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var result = new DepartmentReadDto
            {
                Id = department.Id,
                Name = department.Name
            };

            return CreatedAtAction(nameof(GetById), new { id = department.Id }, result);
        }

        // ✅ PUT: api/departments/5 (admin)
        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentUpdateDto dto)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
            if (department == null) return NotFound();

            var name = dto.Name.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Department name is required.");

            var exists = await _context.Departments
                .AnyAsync(d => d.Id != id && d.Name.ToLower() == name.ToLower());

            if (exists)
                return BadRequest("Another department with that name already exists.");

            department.Name = name;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Department updated." });
        }

        // ✅ DELETE: api/departments/5 (admin)
        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
            if (department == null) return NotFound();

            var hasUsers = await _context.Users.AnyAsync(u => u.DepartmentId == id);
            if (hasUsers)
                return BadRequest("Cannot delete department because users are linked to it.");

            var hasTasks = await _context.Tasks.AnyAsync(t => t.DepartmentId == id);
            if (hasTasks)
                return BadRequest("Cannot delete department because tasks are linked to it.");

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Department deleted." });
        }
    }
}

