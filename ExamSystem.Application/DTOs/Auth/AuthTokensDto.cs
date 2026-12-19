namespace ExamSystem.Application.DTOs.Auth
{
    public class AuthTokensDto
    {
        public string AccessToken { get; set; } = default!;
        public DateTime AccessTokenExpiresAtUtc { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiresAtUtc { get; set; }
    }
}
