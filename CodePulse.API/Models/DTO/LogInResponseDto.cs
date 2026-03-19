namespace CodePulse.API.Models.DTO
{
    public class LogInResponseDto
    {
        public string Email { get; set; }
        public List<string> Roles { get; set; }
    }
}
