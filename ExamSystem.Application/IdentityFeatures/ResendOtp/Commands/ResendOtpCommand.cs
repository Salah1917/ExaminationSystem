using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ResendOtp.Commands;

public record ResendOtpCommand(GenerateOtpInputDto OtpInputDto) : IRequest<ApiResponse<string>>;
