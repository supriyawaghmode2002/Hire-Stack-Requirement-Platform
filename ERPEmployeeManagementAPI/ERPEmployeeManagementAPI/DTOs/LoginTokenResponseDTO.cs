namespace ERPEmployeeAPI.DTOs
{
    public class LoginTokenResponseDto
    {
        public string Token { get; set; } = null!;
        public int UserId { get; set; }
        public string Role { get; set; } = null!;
    }
}
