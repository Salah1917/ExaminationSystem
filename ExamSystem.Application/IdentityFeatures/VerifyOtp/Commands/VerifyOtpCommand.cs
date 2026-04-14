using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.VerifyOtp.Commands;

public record VerifyOtpCommand(VerifyOtpInputDto OtpInputDto) : IRequest<ApiResponse<string>>;
