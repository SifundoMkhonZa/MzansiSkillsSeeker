namespace MzansiSkillsSeeker.DTOs
{
    public class TaskUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public DateTime Deadline { get; set; }
        public string? AttachmentUrl { get; set; }
    }
}
