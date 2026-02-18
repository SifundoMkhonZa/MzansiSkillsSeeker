namespace MzansiSkillsSeeker.Models
{
    public class UserSkill
    {
        public string UserId { get; set; } = string.Empty;
        public JobSeeker User { get; set; } = null!;

        public int SkillId { get; set; }
        public Skill Skill { get; set; } = null!;

        public string Level { get; set; } = "Beginner";
    }

}
