namespace MzansiSkillsSeeker.DTOs
{
    public class UserSkillReadDto
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public string Level { get; set; } = "Beginner";
    }
}

