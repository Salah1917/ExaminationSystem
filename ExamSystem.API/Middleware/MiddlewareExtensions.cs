using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ExamSystem.API.Middleware
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UsePlatformHardening(this IApplicationBuilder app)
        {
            // 1. Correlation ID - outermost so every request is traced
            app.UseMiddleware<CorrelationIdMiddleware>();

            // 2. Global exception handling - catches everything downstream
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // 3. Content-Type enforcement - rejects invalid write requests early
            app.UseMiddleware<ContentTypeMiddleware>();

            // 4. Rate limiting - protects auth endpoints before they reach controllers
            app.UseMiddleware<RateLimitingMiddleware>();

            return app;
        }
    }
}
