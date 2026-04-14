

using ExamSystem.Application.DTOs.Auth;

namespace ExamSystem.Application.Interfaces.Auth
{
    public interface IJwtTokenService
    {
        Task<(string Token, DateTime ExpiresAtUtc)> GenerateAccessTokenAsync(Guid UserId , string Email , string role);
        string GenerateRefreshToken();
    }
}
