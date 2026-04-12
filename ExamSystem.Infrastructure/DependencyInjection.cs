using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Interfaces.Exams;
using ExamSystem.Application.Interfaces.Validation;
using ExamSystem.Infrastructure.Identity;
using ExamSystem.Infrastructure.Persistence.Context;
using ExamSystem.Infrastructure.Repositories;
using ExamSystem.Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure;

public static class DependencyInjection
{
    public static async Task<IServiceCollection> AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        //connectionString
        services.AddDbContext<AppDBcontext>(o => o.UseSqlServer(connectionString));

        //Generic Repository
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        //Other Repositories
        services.AddScoped<IExamRepository, ExamRepo>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<AppDBcontext>()
        .AddDefaultTokenProviders();
        services.AddScoped<IOtpService, OtpService>();
        services.AddMemoryCache();
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDBcontext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IJwtTokenService , JwtTokenService>();
        services.AddScoped<IIdentityService , IdentityService>();

        return services;
    }

}
