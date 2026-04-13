namespace ExamSystem.Application.Interfaces.Auth;

public interface IPasswordResetService
{
    // Generates a password reset token for the user
    Task<(bool Success, string Token, string? Error)> GenerateResetTokenAsync(string email);

    // Validates and resets the password using the token
    Task<(bool Success, string? Error)> ResetPasswordAsync(string email, string token, string newPassword);

    // Validates if the reset token is valid
    Task<(bool IsValid, string? Error)> ValidateResetTokenAsync(string email, string token);
}
