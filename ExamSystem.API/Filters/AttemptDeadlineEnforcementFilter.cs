using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Attempts.Orchestrator;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.API.Filters;

public class AttemptDeadlineEnforcementFilter : IAsyncActionFilter
{
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;
    private readonly IMediator _mediator;

    public AttemptDeadlineEnforcementFilter(
        IGenericRepository<QuizAttempt, Guid> attemptRepo,
        IMediator mediator)
    {
        _attemptRepo = attemptRepo;
        _mediator = mediator;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var path = context.HttpContext.Request.Path.Value;
        if (string.IsNullOrWhiteSpace(path) ||
            !path.Contains("/attempts", StringComparison.OrdinalIgnoreCase))
        {
            await next();
            return;
        }

        var hasId = context.RouteData.Values.TryGetValue("id", out var idValue)
            || context.RouteData.Values.TryGetValue("attemptId", out idValue);

        if (!hasId || idValue is null || !Guid.TryParse(idValue.ToString(), out var attemptId))
        {
            await next();
            return;
        }

        var attempt = await _attemptRepo.GetQueryable()
            .AsNoTracking()
            .Where(a => a.Id == attemptId && !a.IsDeleted)
            .Select(a => new { a.Id, a.Deadline, a.Status })
            .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

        if (attempt is null)
        {
            await next();
            return;
        }

        if (DateTime.UtcNow <= attempt.Deadline)
        {
            await next();
            return;
        }

        if (attempt.Status != AttemptStatus.Submitted &&
            attempt.Status != AttemptStatus.Completed)
        {
            // The requester is the attempt owner (authenticated via [Authorize] on the controller).
            var userIdValue = context.HttpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.TryParse(userIdValue, out var uid) ? uid : Guid.Empty;

            await _mediator.Send(new SubmitAttemptOrchestratorCommand
            {
                AttemptId = attemptId,
                UserId = userId
            }, context.HttpContext.RequestAborted);
        }

        var response = ResponseFactory.Failure<object>(
            ResponseCodes.Gone,
            "Attempt deadline has passed.");

        context.Result = new ObjectResult(response)
        {
            StatusCode = StatusCodes.Status410Gone
        };
    }
}
