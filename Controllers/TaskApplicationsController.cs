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
    public class TaskApplicationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskApplicationsController(AppDbContext context)
        {
            _context = context;
        }

        private string? CurrentUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // ✅ APPLY (JobSeeker only)
        [Authorize(Roles = "jobseeker")]
        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] ApplyTaskDto dto)
        {
            var seekerId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(seekerId))
                return Unauthorized("Invalid token.");

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == dto.TaskId);
            if (task == null)
                return NotFound("Task not found.");

            // ✅ Only allow apply when task is Open
            if (task.Status != TaskItemStatus.Open)
                return BadRequest($"Cannot apply. Task status is '{task.Status}'.");

            // Prevent duplicate apply
            var alreadyApplied = await _context.TaskApplications
                .AnyAsync(a => a.TaskId == dto.TaskId && a.JobSeekerId == seekerId);

            if (alreadyApplied)
                return BadRequest("You already applied for this task.");

            var application = new TaskApplication
            {
                TaskId = dto.TaskId,
                JobSeekerId = seekerId,
                Status = "Applied",
                AppliedAt = DateTime.UtcNow
            };

            _context.TaskApplications.Add(application);
            await _context.SaveChangesAsync();

            return Ok(application);
        }

        // ✅ ASSIGN (Hire only, must own the task)
        [Authorize(Roles = "hire")]
        [HttpPost("{applicationId:int}/assign")]
        public async Task<IActionResult> Assign(int applicationId)
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var application = await _context.TaskApplications
                .Include(a => a.Task)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application == null)
                return NotFound("Application not found.");

            // Ensure the logged-in hire owns this task
            if (application.Task.HireId != hireId)
                return Forbid("You can only assign applicants for your own tasks.");

            // ✅ Can only assign if task is Open
            if (application.Task.Status != TaskItemStatus.Open)
                return BadRequest($"Task cannot be assigned because it is '{application.Task.Status}'.");

            // Mark winner as Assigned, others as Rejected
            var allApps = await _context.TaskApplications
                .Where(a => a.TaskId == application.TaskId)
                .ToListAsync();

            foreach (var app in allApps)
            {
                app.Status = (app.Id == applicationId) ? "Assigned" : "Rejected";
            }

            // ✅ Update task status
            application.Task.Status = TaskItemStatus.InProgress;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Task assigned successfully.", assignedApplicationId = applicationId });
        }

        // ✅ SUBMIT (JobSeeker only, must be assigned)
        [Authorize(Roles = "jobseeker")]
        [HttpPost("{applicationId:int}/submit")]
        public async Task<IActionResult> Submit(int applicationId, [FromBody] SubmitTaskDto dto)
        {
            var seekerId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(seekerId))
                return Unauthorized("Invalid token.");

            var application = await _context.TaskApplications
                .Include(a => a.Task)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application == null)
                return NotFound("Application not found.");

            // Must be the same seeker
            if (application.JobSeekerId != seekerId)
                return Forbid("You can only submit your own assigned task.");

            // Must be assigned first
            if (application.Status != "Assigned")
                return BadRequest("You can only submit after being assigned.");

            if (string.IsNullOrWhiteSpace(dto.SubmissionUrl))
                return BadRequest("SubmissionUrl is required.");

            application.SubmissionUrl = dto.SubmissionUrl;
            application.Status = "Completed";

            // ✅ Update task status
            application.Task.Status = TaskItemStatus.Completed;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Submission uploaded.", applicationId });
        }

        // ✅ GET my applications (JobSeeker)
        [Authorize(Roles = "jobseeker")]
        [HttpGet("mine")]
        public async Task<IActionResult> Mine()
        {
            var seekerId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(seekerId))
                return Unauthorized("Invalid token.");

            var apps = await _context.TaskApplications
                .Include(a => a.Task)
                .Where(a => a.JobSeekerId == seekerId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            return Ok(apps);
        }

        // ✅ GET applications for a task (Hire must own task)
        [Authorize(Roles = "hire")]
        [HttpGet("task/{taskId:int}")]
        public async Task<IActionResult> ForTask(int taskId)
        {
            var hireId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(hireId))
                return Unauthorized("Invalid token.");

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null)
                return NotFound("Task not found.");

            if (task.HireId != hireId)
                return Forbid("You can only view applications for your own tasks.");

            var apps = await _context.TaskApplications
                .Include(a => a.JobSeeker)
                .Where(a => a.TaskId == taskId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            return Ok(apps);
        }
    }
}

