namespace MzansiSkillsSeeker.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<TaskItem> TaskPosted { get; set; } = new List<TaskItem>();
    }

}
