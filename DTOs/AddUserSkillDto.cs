namespace MzansiSkillsSeeker.DTOs
{
    public class AddUserSkillDto
    {
        public int SkillId { get; set; }
        public string Level { get; set; } = "Beginner"; // Beginner/Intermediate/Advanced
    }
}

