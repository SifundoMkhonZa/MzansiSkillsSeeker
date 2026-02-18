namespace MzansiSkillsSeeker.DTOs
{
    public class UserReadDto
    {
        public string UserId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int DepartmentId { get; set; }
    }

}
