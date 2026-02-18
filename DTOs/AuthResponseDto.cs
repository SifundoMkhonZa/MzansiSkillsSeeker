namespace MzansiSkillsSeeker.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public UserReadDto User { get; set; } = null!;
    }

}
