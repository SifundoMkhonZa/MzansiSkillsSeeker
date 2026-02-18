using MzansiSkillsSeeker.Enums;

namespace MzansiSkillsSeeker.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public string HireId { get; set; } = string.Empty; // ✅ string
        public Hire Hire { get; set; } = null!;

        public DateTime Deadline { get; set; }

        public TaskItemStatus Status { get; set; } = TaskItemStatus.Open;
        public string? AttachmentUrl { get; set; }

        public ICollection<TaskApplication> Applications { get; set; } = new List<TaskApplication>();
        public ICollection<Rating> Ratings { get; set; } = new List<Rating>(); // ✅ helpful
    }

}
