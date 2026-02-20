using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.Enums;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // -------------------- USERS --------------------

        // ✅ List users (optionally filter by role)
        // GET: api/admin/users?role=hire|jobseeker|admin
        [HttpGet("users")]
        public async Task<IActionResult> Users([FromQuery] string? role)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(role))
            {
                var r = role.Trim().ToLowerInvariant();
                query = query.Where(u => EF.Property<string>(u, "Role") == r);
            }

            var users = await query
                .OrderBy(u => EF.Property<string>(u, "Role"))
                .ThenBy(u => u.LastName)
                .Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    Role = EF.Property<string>(u, "Role"),
                    u.DepartmentId,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        // ✅ Activate/Deactivate user
        // PUT: api/admin/users/{userId}/active?value=true|false
        [HttpPut("users/{userId}/active")]
        public async Task<IActionResult> SetUserActive(string userId, [FromQuery] bool value)
        {
            if (!Guid.TryParse(userId, out _))
                return BadRequest("Invalid user ID format.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return NotFound("User not found.");

            // Optional safety: prevent deactivating admins
            var role = await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => EF.Property<string>(u, "Role"))
                .FirstOrDefaultAsync();

            if (role == "admin" && value == false)
                return BadRequest("You cannot deactivate an admin account.");

            user.IsActive = value;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"User {(value ? "activated" : "deactivated")}." });
        }

        // -------------------- TASKS --------------------

        // ✅ List tasks (filters)
        // GET: api/admin/tasks?status=Open&departmentId=1
        [HttpGet("tasks")]
        public async Task<IActionResult> Tasks([FromQuery] TaskItemStatus? status, [FromQuery] int? departmentId)
        {
            var query = _context.Tasks
                .Include(t => t.Department)
                .Include(t => t.Hire)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (departmentId.HasValue)
                query = query.Where(t => t.DepartmentId == departmentId.Value);

            var tasks = await query
                .OrderByDescending(t => t.Id)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Status,
                    t.Deadline,
                    t.DepartmentId,
                    Department = t.Department.Name,
                    Hire = new { t.Hire.UserId, t.Hire.FirstName, t.Hire.LastName, t.Hire.Email }
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // ✅ Delete a task (admin moderation)
        // DELETE: api/admin/tasks/5
        [HttpDelete("tasks/{taskId:int}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null) return NotFound("Task not found.");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Task deleted by admin." });
        }

        // -------------------- RATINGS --------------------

        // ✅ Get ratings for a jobseeker (admin view)
        // GET: api/admin/ratings/jobseeker/{jobSeekerId}
        [HttpGet("ratings/jobseeker/{jobSeekerId}")]
        public async Task<IActionResult> RatingsForJobSeeker(string jobSeekerId)
        {
            if (!Guid.TryParse(jobSeekerId, out _))
                return BadRequest("Invalid user ID format.");

            var ratings = await _context.Ratings
                .Where(r => r.JobSeekerId == jobSeekerId)
                .Include(r => r.Task)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new
                {
                    r.Id,
                    r.TaskId,
                    TaskTitle = r.Task.Title,
                    r.Score,
                    r.Comment,
                    r.CreatedAt,
                    r.HireId
                })
                .ToListAsync();

            return Ok(ratings);
        }

        // ✅ Get ratings for a task (admin view)
        // GET: api/admin/ratings/task/5
        [HttpGet("ratings/task/{taskId:int}")]
        public async Task<IActionResult> RatingsForTask(int taskId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.TaskId == taskId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new
                {
                    r.Id,
                    r.TaskId,
                    r.Score,
                    r.Comment,
                    r.CreatedAt,
                    r.JobSeekerId,
                    r.HireId
                })
                .ToListAsync();

            return Ok(ratings);
        }

        // -------------------- LOOKUPS --------------------

        // ✅ List departments
        [HttpGet("departments")]
        public async Task<IActionResult> Departments()
        {
            var departments = await _context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new { d.Id, d.Name })
                .ToListAsync();

            return Ok(departments);
        }

        // ✅ List skills
        [HttpGet("skills")]
        public async Task<IActionResult> Skills()
        {
            var skills = await _context.Skills
                .OrderBy(s => s.Name)
                .Select(s => new { s.Id, s.Name })
                .ToListAsync();

            return Ok(skills);
        }
    }
}


