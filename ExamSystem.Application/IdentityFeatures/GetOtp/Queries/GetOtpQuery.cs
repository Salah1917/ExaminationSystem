using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.GetOtp.Queries;

public record GetOtpQuery(string Email) : IRequest<ApiResponse<string>>;
