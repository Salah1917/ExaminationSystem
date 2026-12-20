using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamSystem.API.Middleware
{
    /// <summary>
    /// In-memory rate limiter for sensitive auth endpoints.
    /// Limits login/register/verify-otp to 10 requests per minute per IP.
    /// Returns 429 Too Many Requests with a Retry-After header when exceeded.
    /// </summary>
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;

        // Auth endpoints subject to rate limiting, matched by path prefix.
        private static readonly HashSet<string> _rateLimitedPaths = new(StringComparer.OrdinalIgnoreCase)
        {
            "/api/auth/login",
            "/api/auth/register",
            "/api/auth/verify-otp"
        };

        private const int MaxRequests = 10;
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

        public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method == HttpMethods.Post &&
                _rateLimitedPaths.Contains(context.Request.Path.Value ?? string.Empty))
            {
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                var cacheKey = $"rate_limit:{ip}:{context.Request.Path.Value}";

                var cache = context.RequestServices.GetRequiredService<IMemoryCache>();

                if (!cache.TryGetValue(cacheKey, out RateLimitWindow? window) || window == null || window.ExpiresAt <= DateTime.UtcNow)
                {
                    window = new RateLimitWindow { Count = 0, ExpiresAt = DateTime.UtcNow.Add(Window) };
                }

                window.Count++;

                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = window.ExpiresAt
                };
                cache.Set(cacheKey, window, options);

                if (window.Count > MaxRequests)
                {
                    var retryAfter = (int)Math.Ceiling((window.ExpiresAt - DateTime.UtcNow).TotalSeconds);
                    if (retryAfter < 1) retryAfter = 1;

                    _logger.LogWarning(
                        "Rate limit exceeded {Path} {Ip} {CorrelationId}",
                        context.Request.Path,
                        ip,
                        context.Items["CorrelationId"]);

                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.Headers["Retry-After"] = retryAfter.ToString();
                    context.Response.Headers["Content-Type"] = "application/json";

                    var envelope = new
                    {
                        Success = false,
                        Code = "429",
                        Message = "Too many requests. Please try again later.",
                        Errors = new List<string> { $"Rate limit of {MaxRequests} requests per minute exceeded for this endpoint." }
                    };

                    await context.Response.WriteAsJsonAsync(envelope);
                    return;
                }
            }

            await _next(context);
        }

        private class RateLimitWindow
        {
            public int Count { get; set; }
            public DateTime ExpiresAt { get; set; }
        }
    }
}
