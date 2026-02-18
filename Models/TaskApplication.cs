namespace MzansiSkillsSeeker.Models
{
    public class TaskApplication
    {
        public int Id { get; set; }

        public int TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;

        public string JobSeekerId { get; set; } = string.Empty; // ✅ string
        public JobSeeker JobSeeker { get; set; } = null!;

        public string Status { get; set; } = "Applied";
        public string? SubmissionUrl { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow; // ✅ property
    }

}
