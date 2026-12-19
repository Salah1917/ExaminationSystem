using System;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using MediatR;

namespace ExamSystem.Application.Features.Attempts.Commands.SubmitAttempt;

public record SubmitAttemptCommand(Guid AttemptId, Guid UserId) : IRequest<ApiResponse<SubmitAttemptStateDto>>;
