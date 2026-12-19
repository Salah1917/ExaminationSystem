using ExamSystem.Application.Common.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace ExamSystem.API.Middleware
{
    /// <summary>
    /// Global exception handler that converts unhandled exceptions into a
    /// consistent ApiResponse<T> envelope. Never leaks database connection
    /// strings, stack traces, or other sensitive internals to the client.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var correlationId = context.Items["CorrelationId"]?.ToString() ?? "unknown";

                _logger.LogError(
                    ex,
                    "Unhandled exception {Method} {Path} {CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    correlationId);

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.Headers["Content-Type"] = "application/json";

                var envelope = ResponseFactory.Failure<object>(
                    "500",
                    "An internal server error occurred.",
                    new List<string>
                    {
                        _environment.IsDevelopment() ? ex.Message : "Contact support with the correlation ID."
                    });

                var json = JsonSerializer.Serialize(envelope);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
