using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace ExamSystem.API.Middleware
{
    /// <summary>
    /// Generates or propagates a correlation ID for every request,
    /// exposes it via the X-Correlation-ID response header, and logs
    /// structured request start/completion events without secrets.
    /// </summary>
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationIdMiddleware> _logger;

        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault()
                ?? Guid.NewGuid().ToString();

            context.Items["CorrelationId"] = correlationId;

            context.Response.OnStarting(() =>
            {
                if (!context.Response.Headers.ContainsKey("X-Correlation-ID"))
                {
                    context.Response.Headers["X-Correlation-ID"] = correlationId;
                }
                return Task.CompletedTask;
            });

            var startTime = Stopwatch.GetTimestamp();
            _logger.LogInformation(
                "Request started {Method} {Path} {CorrelationId} {RemoteIp}",
                context.Request.Method,
                context.Request.Path,
                correlationId,
                context.Connection.RemoteIpAddress?.ToString());

            try
            {
                await _next(context);
            }
            finally
            {
                var durationMs = Stopwatch.GetElapsedTime(startTime).TotalMilliseconds;
                _logger.LogInformation(
                    "Request completed {Method} {Path} {StatusCode} {DurationMs:0.00}ms {CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    durationMs,
                    correlationId);
            }
        }
    }
}
