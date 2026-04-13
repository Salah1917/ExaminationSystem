using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Interfaces.Exams;
using ExamSystem.Infrastructure.Identity;
using ExamSystem.Infrastructure.Persistence.Context;
using ExamSystem.Infrastructure.Persistence.UnitOfWork;
using ExamSystem.Infrastructure.Repositories;
using ExamSystem.Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExamSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        //  DbContext
        services.AddDbContext<AppDBcontext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        //  Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        //  Generic Repository
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        //  Identity
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
        })
        .AddEntityFrameworkStores<AppDBcontext>()
        .AddDefaultTokenProviders();

        //  Services
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddMemoryCache();


        //  Repositories
        services.AddScoped<IExamRepository, ExamRepo>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IJwtTokenService , JwtTokenService>();
        services.AddScoped<IIdentityService , IdentityService>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();

        return services;
    }
}