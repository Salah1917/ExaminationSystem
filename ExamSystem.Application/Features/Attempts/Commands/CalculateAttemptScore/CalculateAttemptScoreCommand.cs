using System;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using MediatR;

namespace ExamSystem.Application.Features.Attempts.Commands.CalculateAttemptScore;

public record CalculateAttemptScoreCommand(
	int TotalQuestions,
	int CorrectAnswers,
	decimal QuizPassScore) : IRequest<ApiResponse<AttemptScoreDto>>;
