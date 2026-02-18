namespace MzansiSkillsSeeker.Models
{
    public class JobSeeker : User
    {
        public string Bio { get; set; } = string.Empty;
        public string Portfolio { get; set; } = string.Empty;
        public string ExperienceLevel { get; set; } = string.Empty;

        public override string GetProfileSummary()
            => $"{FirstName} {LastName}, JobSeeker in {ExperienceLevel}, Portfolio: {Portfolio}";

        public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
        public ICollection<TaskApplication> Applications { get; set; } = new List<TaskApplication>();
    }
}
