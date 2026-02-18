namespace MzansiSkillsSeeker.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;

        public string JobSeekerId { get; set; } = string.Empty; // ✅ string
        public JobSeeker JobSeeker { get; set; } = null!;

        public string HireId { get; set; } = string.Empty; // ✅ string
        public Hire Hire { get; set; } = null!;

        public int Score { get; set; }
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
