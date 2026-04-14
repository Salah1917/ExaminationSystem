using ExamSystem.Application.Common;
using ExamSystem.Application.Common.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ExamSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register MediatR services
        //services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AssemblyMarker).Assembly));
        services.AddMediatR(typeof(AssemblyMarker).Assembly);
        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(typeof(AssemblyMarker).Assembly);
        // Pipeline Behaviors 
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));



        return services;
    }
}
