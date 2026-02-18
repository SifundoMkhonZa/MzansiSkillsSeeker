namespace MzansiSkillsSeeker.Models
{
    public class Hire : User
    {
        public string CompanyName { get; set; } = string.Empty;
        public string IsVerified { get; set; } = "False"; // better as bool later
        public string Description { get; set; } = string.Empty;

        public override string GetProfileSummary()
            => $"{CompanyName} ({FirstName} {LastName}) - Verified: {IsVerified}";

        public ICollection<TaskItem> TaskPosted { get; set; } = new List<TaskItem>();
    }
}
