using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ResendOtp.Commands;

public record ResendOtpCommand(string Email, string? IpAddress) : IRequest<ApiResponse<string>>;
