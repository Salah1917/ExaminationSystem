using ExamSystem.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ExamSystem.API.Services;

public class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var userIdValue = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdValue) || !Guid.TryParse(userIdValue, out var userId))
            {
                throw new InvalidOperationException("UserId claim is missing.");
            }

            return userId;
        }
    }
}
