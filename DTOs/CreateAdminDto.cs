namespace MzansiSkillsSeeker.DTOs
{
    public class CreateAdminDto
    {
        public string FirstName { get; set; } = "Admin";
        public string LastName { get; set; } = "User";
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int DepartmentId { get; set; } // you can use any department (or create an "Administration" dept)
        public string DevKey { get; set; } = string.Empty; // simple protection
    }
}

