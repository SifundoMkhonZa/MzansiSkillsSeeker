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
    public class SkillsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SkillsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/skills (public)
        [HttpGet]
        public async Task<ActionResult<List<SkillReadDto>>> GetAll()
        {
            var skills = await _context.Skills
                .OrderBy(s => s.Name)
                .Select(s => new SkillReadDto
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .ToListAsync();

            return Ok(skills);
        }

        // ✅ GET: api/skills/5 (public)
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SkillReadDto>> GetById(int id)
        {
            var skill = await _context.Skills
                .Where(s => s.Id == id)
                .Select(s => new SkillReadDto
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .FirstOrDefaultAsync();

            if (skill == null) return NotFound();
            return Ok(skill);
        }

        // ✅ POST: api/skills (admin)
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SkillCreateDto dto)
        {
            var name = dto.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Skill name is required.");

            var exists = await _context.Skills
                .AnyAsync(s => s.Name.ToLower() == name.ToLower());

            if (exists)
                return BadRequest("Skill already exists.");

            var skill = new Skill { Name = name };

            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();

            var result = new SkillReadDto { Id = skill.Id, Name = skill.Name };

            return CreatedAtAction(nameof(GetById), new { id = skill.Id }, result);
        }

        // ✅ PUT: api/skills/5 (admin)
        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SkillUpdateDto dto)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
            if (skill == null) return NotFound();

            var name = dto.Name.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Skill name is required.");

            var exists = await _context.Skills
                .AnyAsync(s => s.Id != id && s.Name.ToLower() == name.ToLower());

            if (exists)
                return BadRequest("Another skill with that name already exists.");

            skill.Name = name;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skill updated." });
        }

        // ✅ DELETE: api/skills/5 (admin)
        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
            if (skill == null) return NotFound();

            var linked = await _context.UserSkills.AnyAsync(us => us.SkillId == id);
            if (linked)
                return BadRequest("Cannot delete skill because users are linked to it.");

            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skill deleted." });
        }
    }
}

