namespace ExamSystem.Application.DTOs.Auth
{
    public class AuthTokensDto
    {
        public string AccessToken { get; set; } = default!;
        public DateTime AccessTokenExpiresAtUtc { get; set; }
    }
}
