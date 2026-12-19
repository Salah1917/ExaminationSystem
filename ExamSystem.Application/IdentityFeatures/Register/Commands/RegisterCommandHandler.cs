using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Entities.Students;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.IdentityFeatures.Register.Commands
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<string>>
    {
        private readonly IIdentityService _identityService;
        private readonly IGenericRepository<Student, Guid> _studentRepo;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(IIdentityService identityService, IGenericRepository<Student, Guid> studentRepo, IUnitOfWork unitOfWork)
        {
            _identityService = identityService;
            _studentRepo = studentRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var exists = await _identityService.IsEmailExistsAsync(request.Email);

            if (exists)
                return ResponseFactory.Failure<string>("409", "Email already exists", null);

            var result = await _identityService.CreateUserAsync(request.Email, request.Password, request.FullName);

            if (!result.Success)
                return ResponseFactory.Failure<string>("422", string.Join(", ", result.Errors));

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
                }
            }

            return ResponseFactory.Success("201", "User created");
        }
    }
}
