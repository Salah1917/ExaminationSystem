using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Enums;
using ExamSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Infrastructure.Repositories;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> IsEmailExistsAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user != null;
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(
        string email,
        string password,
        string fullName)
    {
        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            FullName = fullName,
            AccountStatus = AccountStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);

        return (
            result.Succeeded,
            result.Errors.Select(e => e.Description)
        );
    }
}
