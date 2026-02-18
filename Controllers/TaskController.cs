using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.DTOs;
using MzansiSkillsSeeker.Enums;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        private string? CurrentUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Create task (Hire only)
        [Authorize(Roles = "hire")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskCreateDto dto)
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var task = new TaskItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                DepartmentId = dto.DepartmentId,
                HireId = hireId,
                Deadline = dto.Deadline,
                AttachmentUrl = dto.AttachmentUrl,
                Status = TaskItemStatus.Open
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        // Get all tasks (optional filters)
        // status values: Open, InProgress, Completed, Reviewed
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? departmentId, [FromQuery] TaskItemStatus? status)
        {
            var query = _context.Tasks
                .Include(t => t.Department)
                .Include(t => t.Hire)
                .AsQueryable();

            if (departmentId.HasValue)
                query = query.Where(t => t.DepartmentId == departmentId.Value);

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            var tasks = await query
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            return Ok(tasks);
        }

        // Get task by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Department)
                .Include(t => t.Hire)
                .Include(t => t.Applications)
                .Include(t => t.Ratings)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();
            return Ok(task);
        }

        // Get tasks posted by the logged-in hire
        [Authorize(Roles = "hire")]
        [HttpGet("mine")]
        public async Task<IActionResult> Mine()
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var tasks = await _context.Tasks
                .Where(t => t.HireId == hireId)
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            return Ok(tasks);
        }

        // Update task (Hire only, must own task)
        [Authorize(Roles = "hire")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDto dto)
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();

            if (task.HireId != hireId)
                return Forbid("You can only update your own tasks.");

            if (task.Status == TaskItemStatus.Reviewed)
                return BadRequest("Reviewed tasks cannot be edited.");

            task.Title = dto.Title.Trim();
            task.Description = dto.Description.Trim();
            task.DepartmentId = dto.DepartmentId;
            task.Deadline = dto.Deadline;
            task.AttachmentUrl = dto.AttachmentUrl;

            await _context.SaveChangesAsync();
            return Ok(task);
        }

        // Delete task (Hire only, must own task)
        [Authorize(Roles = "hire")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();

            if (task.HireId != hireId)
                return Forbid("You can only delete your own tasks.");

            if (task.Status is TaskItemStatus.InProgress or TaskItemStatus.Completed or TaskItemStatus.Reviewed)
                return BadRequest("You cannot delete a task that is already in progress/completed.");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Task deleted." });
        }
    }
}

