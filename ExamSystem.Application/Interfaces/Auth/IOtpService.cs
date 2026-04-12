namespace ExamSystem.Application.Interfaces.Auth;

public interface IOtpService
{
    Task<(bool Success, string Message)> VerifyOtpAsync(string email, string code);
    Task<(bool Success, string Message, string? GeneratedOtp)> GenerateAndSendOtpAsync(string email, string? ipAddress);
}
