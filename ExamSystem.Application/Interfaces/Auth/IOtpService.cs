using ExamSystem.Application.DTOs.Auth;

namespace ExamSystem.Application.Interfaces.Auth;

public interface IOtpService
{
    Task<VerifyOtpOutputDto> VerifyOtpAsync(VerifyOtpInputDto verifyOtpInput);
    Task<GenerateOtpOutputDto> GenerateAndSendOtpAsync(GenerateOtpInputDto generateOtpInput);
}
