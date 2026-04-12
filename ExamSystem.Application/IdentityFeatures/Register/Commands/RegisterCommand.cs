using ExamSystem.Application.Common.Responses;
using FluentValidation;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.Register.Commands;

public record RegisterCommand( string Email , string Password , string FullName): IRequest<ApiResponse<string>>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.FullName)
            .NotEmpty()
            .MinimumLength(3);
    }
}

