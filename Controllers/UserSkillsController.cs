using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MzansiSkillsSeeker.Data;
using MzansiSkillsSeeker.DTOs;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserSkillsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserSkillsController(AppDbContext context)
        {
            _context = context;
        }

        private string? CurrentUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        private static bool IsValidLevel(string level)
        {
            var v = (level ?? "").Trim().ToLower();
            return v is "beginner" or "intermediate" or "advanced";
        }

        private static string NormalizeLevel(string level)
        {
            var v = level.Trim().ToLower();
            return v switch
            {
                "beginner" => "Beginner",
                "intermediate" => "Intermediate",
                "advanced" => "Advanced",
                _ => "Beginner"
            };
        }

        // ✅ Add skill to MY profile (JobSeeker only)
        [Authorize(Roles = "jobseeker")]
        [HttpPost("me")]
        public async Task<IActionResult> AddToMe([FromBody] AddUserSkillDto dto)
        {
            var userId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("Invalid token.");

            // Check skill exists
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == dto.SkillId);
            if (skill == null)
                return NotFound("Skill not found.");

            // Validate level
            if (!IsValidLevel(dto.Level))
                return BadRequest("Level must be Beginner, Intermediate, or Advanced.");

            // Prevent duplicate
            var already = await _context.UserSkills
                .AnyAsync(us => us.UserId == userId && us.SkillId == dto.SkillId);

            if (already)
                return BadRequest("You already have this skill.");

            var userSkill = new UserSkill
            {
                UserId = userId,
                SkillId = dto.SkillId,
                Level = NormalizeLevel(dto.Level)
            };

            _context.UserSkills.Add(userSkill);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skill added to profile." });
        }

        // ✅ Update level for an existing skill (JobSeeker only)
        [Authorize(Roles = "jobseeker")]
        [HttpPut("me/{skillId:int}/level")]
        public async Task<IActionResult> UpdateLevel(int skillId, [FromBody] UpdateUserSkillLevelDto dto)
        {
            var userId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("Invalid token.");

            if (!IsValidLevel(dto.Level))
                return BadRequest("Level must be Beginner, Intermediate, or Advanced.");

            var userSkill = await _context.UserSkills
                .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillId == skillId);

            if (userSkill == null)
                return NotFound("Skill not found on your profile.");

            userSkill.Level = NormalizeLevel(dto.Level);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skill level updated." });
        }

        // ✅ Remove skill from MY profile (JobSeeker only)
        [Authorize(Roles = "jobseeker")]
        [HttpDelete("me/{skillId:int}")]
        public async Task<IActionResult> RemoveFromMe(int skillId)
        {
            var userId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("Invalid token.");

            var userSkill = await _context.UserSkills
                .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillId == skillId);

            if (userSkill == null)
                return NotFound("Skill not found on your profile.");

            _context.UserSkills.Remove(userSkill);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skill removed from profile." });
        }

        // ✅ Get MY skills (JobSeeker only)
        [Authorize(Roles = "jobseeker")]
        [HttpGet("me")]
        public async Task<ActionResult<List<UserSkillReadDto>>> GetMySkills()
        {
            var userId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("Invalid token.");

            var skills = await _context.UserSkills
                .Where(us => us.UserId == userId)
                .Include(us => us.Skill)
                .OrderBy(us => us.Skill.Name)
                .Select(us => new UserSkillReadDto
                {
                    SkillId = us.SkillId,
                    SkillName = us.Skill.Name,
                    Level = us.Level
                })
                .ToListAsync();

            return Ok(skills);
        }

        // ✅ Public: Get skills for a specific jobseeker
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<UserSkillReadDto>>> GetSkillsForUser(string userId)
        {
            if (!Guid.TryParse(userId, out _))
                return BadRequest("Invalid user ID format.");

            var skills = await _context.UserSkills
                .Where(us => us.UserId == userId)
                .Include(us => us.Skill)
                .OrderBy(us => us.Skill.Name)
                .Select(us => new UserSkillReadDto
                {
                    SkillId = us.SkillId,
                    SkillName = us.Skill.Name,
                    Level = us.Level
                })
                .ToListAsync();

            return Ok(skills);
        }
    }
}

