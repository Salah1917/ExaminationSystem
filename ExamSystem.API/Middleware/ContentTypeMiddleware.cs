using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExamSystem.API.Middleware
{
    /// <summary>
    /// Enforces Content-Type: application/json on write endpoints
    /// (POST, PUT, PATCH, DELETE). Returns 415 Unsupported Media Type
    /// when the content type is missing or invalid.
    /// </summary>
    public class ContentTypeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ContentTypeMiddleware> _logger;

        private static readonly HashSet<string> _writeMethods = new(StringComparer.OrdinalIgnoreCase)
        {
            HttpMethods.Post,
            HttpMethods.Put,
            HttpMethods.Patch,
            HttpMethods.Delete
        };

        public ContentTypeMiddleware(RequestDelegate next, ILogger<ContentTypeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (_writeMethods.Contains(context.Request.Method))
            {
                var contentType = context.Request.ContentType;
                if (string.IsNullOrWhiteSpace(contentType) ||
                    !contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning(
                        "Invalid or missing Content-Type {ContentType} on {Method} {Path} {CorrelationId}",
                        contentType ?? "<none>",
                        context.Request.Method,
                        context.Request.Path,
                        context.Items["CorrelationId"]);

                    context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
                    context.Response.Headers["Content-Type"] = "application/json";

                    var envelope = new
                    {
                        Success = false,
                        Code = "415",
                        Message = "Unsupported media type.",
                        Errors = new List<string> { "Content-Type must be application/json." }
                    };

                    await context.Response.WriteAsJsonAsync(envelope);
                    return;
                }
            }

            await _next(context);
        }
    }
}
