using ExamSystem.Application.Common.Responses;
using FluentValidation;
using MediatR;

namespace ExamSystem.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var results = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = results
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Any())
            {
                var errors = failures.Select(f => f.ErrorMessage).ToList();

                // If TResponse is ApiResponse<T>, return a structured failure instead of throwing
                var responseType = typeof(TResponse);
                if (responseType.IsGenericType &&
                    responseType.GetGenericTypeDefinition() == typeof(ApiResponse<>))
                {
                    var dataType = responseType.GetGenericArguments()[0];
                    var failureMethod = typeof(ResponseFactory)
                        .GetMethod(nameof(ResponseFactory.Failure))!
                        .MakeGenericMethod(dataType);

                    return (TResponse)failureMethod.Invoke(null, new object?[] { "422", "Validation failed.", errors })!;
                }

                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}