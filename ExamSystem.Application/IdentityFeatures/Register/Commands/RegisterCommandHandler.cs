using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Entities.Students;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.IdentityFeatures.Register.Commands
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<string>>
    {
        private readonly IIdentityService _identityService;
        private readonly IGenericRepository<Student, Guid> _studentRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RegisterCommandHandler> _logger;

        public RegisterCommandHandler(IIdentityService identityService, IGenericRepository<Student, Guid> studentRepo, IUnitOfWork unitOfWork, ILogger<RegisterCommandHandler> logger)
        {
            _identityService = identityService;
            _studentRepo = studentRepo;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var correlationId = "register";
            var exists = await _identityService.IsEmailExistsAsync(request.Email);

            if (exists)
            {
                _logger.LogWarning(
                    "Register failed: email already exists {Email} {CorrelationId}",
                    request.Email,
                    correlationId);
                return ResponseFactory.Failure<string>("409", "Email already exists", null);
            }

            var result = await _identityService.CreateUserAsync(request.Email, request.Password, request.FullName);

            if (!result.Success)
            {
                _logger.LogWarning(
                    "Register failed: user creation failed {Email} {Errors} {CorrelationId}",
                    request.Email,
                    string.Join(", ", result.Errors),
                    correlationId);
                return ResponseFactory.Failure<string>("422", string.Join(", ", result.Errors));
            }

            // Provision Student profile (idempotent) so the user can start quizzes.
            var user = await _identityService.FindByEmailAsync(request.Email);
            if (user != null)
            {
                var existingStudent = await _studentRepo.GetQueryable()
                    .FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken);

                if (existingStudent == null)
                {
                    await _studentRepo.AddAsync(new Student
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id
                    });

                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation(
                        "Register success: user created and student provisioned {UserId} {Email} {CorrelationId}",
                        user.Id,
                        request.Email,
                        correlationId);
                }
                else
                {
                    _logger.LogInformation(
                        "Register success: user created, student already exists {UserId} {Email} {CorrelationId}",
                        user.Id,
                        request.Email,
                        correlationId);
                }
            }

            return ResponseFactory.Success("201", "User created");
        }
    }
}
