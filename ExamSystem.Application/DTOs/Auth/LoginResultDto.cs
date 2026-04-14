namespace ExamSystem.Application.DTOs.Auth
{
    public class LoginResultDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = default!;
        public string Role { get; set; } = default!;

        public string RefreshToken { get; set; } = default!;
        public DateTime RefreshTokenExpiresAtUtc { get; set; }

        public AuthTokensDto AuthTokens { get; set; } = default!;

    }
}
