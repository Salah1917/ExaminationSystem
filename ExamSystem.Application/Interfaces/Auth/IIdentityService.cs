using ExamSystem.Application.DTOs.Auth;

namespace ExamSystem.Application.Interfaces.Auth;

public interface IIdentityService
{
    Task<bool> IsEmailExistsAsync(string email);

    Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(
        string email,
        string password,
        string fullName);

    Task<UserAuthDto?> FindByEmailAsync(string email);
    Task<UserAuthDto?> FindByIdAsync(Guid userId);
    Task<bool> CheckPasswordAsync(string email , string password);
    Task<bool> IsLockedOutAsync(Guid userId);
    Task<int> IncrementFailedCountAsync(Guid userId);
    Task ResetAccessFailedCountAsync(Guid userId);
    Task LockUserFor15MinutesAsync(Guid userId);
    Task<IList<string>> GetRolesAsync(Guid userId);
    Task UpdateUserAsync(Guid userId);
    
    // Updates password for user by email
    Task<(bool Success, IEnumerable<string> Errors)> UpdatePasswordAsync(string email, string newPassword);

    // Invalidates refresh tokens and sessions for user
    Task<bool> InvalidateUserSessionsAsync(Guid userId);
}
