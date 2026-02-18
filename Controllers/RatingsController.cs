using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.DTOs;
using MzansiSkillsSeeker.Enums;   // ✅ IMPORTANT
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RatingsController(AppDbContext context)
        {
            _context = context;
        }

        private string? CurrentUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // ✅ Rate a completed task (Hire only)
        [Authorize(Roles = "hire")]
        [HttpPost]
        public async Task<IActionResult> Rate([FromBody] RateTaskDto dto)
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var task = await _context.Tasks
                .Include(t => t.Applications)
                .FirstOrDefaultAsync(t => t.Id == dto.TaskId);

            if (task == null)
                return NotFound("Task not found.");

            // Ensure logged-in hire owns task
            if (task.HireId != hireId)
                return Forbid("You can only rate your own tasks.");

            // ✅ Task must be completed (enum check)
            if (task.Status != TaskItemStatus.Completed)
                return BadRequest("Task must be completed before rating.");

            // Validate score
            if (dto.Score < 1 || dto.Score > 5)
                return BadRequest("Score must be between 1 and 5.");

            // Prevent duplicate rating (one rating per task)
            var alreadyRated = await _context.Ratings
                .AnyAsync(r => r.TaskId == dto.TaskId);

            if (alreadyRated)
                return BadRequest("This task has already been rated.");

            // Get the completed application (JobSeeker who submitted)
            var completedApplication = task.Applications
                .FirstOrDefault(a => a.Status == "Completed");

            if (completedApplication == null)
                return BadRequest("No completed application found.");

            var rating = new Rating
            {
                TaskId = dto.TaskId,
                HireId = hireId,
                JobSeekerId = completedApplication.JobSeekerId,
                Score = dto.Score,
                Comment = dto.Comment
            };

            _context.Ratings.Add(rating);

            // ✅ Update task status to Reviewed (enum assignment)
            task.Status = TaskItemStatus.Reviewed;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Task rated successfully.", ratingId = rating.Id });
        }

        // ✅ Get ratings for a JobSeeker
        [HttpGet("seeker/{jobSeekerId}")]
        public async Task<IActionResult> GetForSeeker(string jobSeekerId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.JobSeekerId == jobSeekerId)
                .Include(r => r.Task)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(ratings);
        }

        // ✅ Get ratings for a specific task
        [HttpGet("task/{taskId:int}")]
        public async Task<IActionResult> GetForTask(int taskId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.TaskId == taskId)
                .Include(r => r.JobSeeker)
                .Include(r => r.Hire)
                .ToListAsync();

            return Ok(ratings);
        }
    }
}
