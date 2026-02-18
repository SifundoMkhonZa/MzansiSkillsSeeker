namespace MzansiSkillsSeeker.Models
{
    public class User
    {
        public string UserId { get; set; } = Guid.NewGuid().ToString();

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // You can keep Role for display, but EF discriminator already uses "Role"
        public string Role { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }   // ✅ add navigation (recommended)

        public string PhoneNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ProfileImageUrl { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // ✅ DateTime not string

        public virtual string GetProfileSummary()
            => $"{FirstName} {LastName}, Role: {Role}";
    }
}
