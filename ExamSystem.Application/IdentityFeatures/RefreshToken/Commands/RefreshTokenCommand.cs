using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces.Auth;
using FluentValidation;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.RefreshToken.Commands
{
    public record RefreshTokenCommand(string RefreshToken) : IRequest<ApiResponse<AuthTokensDto>>;

    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is required.");
        }
    }
}
