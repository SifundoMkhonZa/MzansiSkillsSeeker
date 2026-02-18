namespace MzansiSkillsSeeker.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    }
}
