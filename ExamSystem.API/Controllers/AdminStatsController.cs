using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Stats;
using ExamSystem.Application.Features.Stats.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ExamSystem.API.Controllers;

[Route("api/admin")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminStatsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminStatsController> _logger;

    public AdminStatsController(IMediator mediator, ILogger<AdminStatsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns aggregate admin stats: total_users, active_users_today,
    /// total_quizzes, total_attempts, avg_pass_rate. Cached for 5 minutes.
    /// </summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString() ?? "unknown";
        _logger.LogInformation(
            "Admin stats requested {CorrelationId}",
            correlationId);

        var result = await _mediator.Send(new GetAdminStatsQuery());
        return Ok(result);
    }

    /// <summary>
    /// Returns admin analytics with optional from/to/diploma_id filters.
    /// Cached for 10 minutes. Returns 200 with empty arrays when no data matches.
    /// </summary>
    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics(
        [FromQuery(Name = "from")] DateTime? from,
        [FromQuery(Name = "to")] DateTime? to,
        [FromQuery(Name = "diploma_id")] Guid? diplomaId)
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString() ?? "unknown";
        _logger.LogInformation(
            "Admin analytics requested {From} {To} {DiplomaId} {CorrelationId}",
            from,
            to,
            diplomaId,
            correlationId);

        var result = await _mediator.Send(new GetAdminAnalyticsQuery(from, to, diplomaId));
        return Ok(result);
    }
}
