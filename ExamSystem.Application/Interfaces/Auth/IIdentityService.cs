namespace ExamSystem.Application.Interfaces.Auth;

public interface IIdentityService
{
    Task<bool> IsEmailExistsAsync(string email);

    Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(
        string email,
        string password,
        string fullName);
}
