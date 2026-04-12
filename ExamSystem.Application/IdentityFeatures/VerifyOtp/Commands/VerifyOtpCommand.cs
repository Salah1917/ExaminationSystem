using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.VerifyOtp.Commands;

public record VerifyOtpCommand(string Email, string Code) : IRequest<ApiResponse<string>>;
