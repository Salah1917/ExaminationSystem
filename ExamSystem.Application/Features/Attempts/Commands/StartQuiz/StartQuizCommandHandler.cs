using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Entities.Students;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Commands.StartQuiz
{
    public class StartQuizCommandHandler : IRequestHandler<StartQuizCommand, ApiResponse<StartQuizResponseDto>>
    {
        private readonly IGenericRepository<Student, Guid> _studentRepo;
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;
        private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;
        private readonly IGenericRepository<AttemptAnswer, int> _answerRepo;
        private readonly IUnitOfWork _unitOfWork;

        public StartQuizCommandHandler(
            IGenericRepository<Student, Guid> studentRepo,
            IGenericRepository<Quiz, Guid> quizRepo,
            IGenericRepository<QuizAttempt, Guid> attemptRepo,
            IGenericRepository<AttemptAnswer, int> answerRepo,
            IUnitOfWork unitOfWork)
        {
            _studentRepo = studentRepo;
            _quizRepo = quizRepo;
            _attemptRepo = attemptRepo;
            _answerRepo = answerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<StartQuizResponseDto>> Handle(
            StartQuizCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Resolve student by auth user id
            var student = await _studentRepo.GetQueryable()
                .FirstOrDefaultAsync(s => s.UserId == request.UserId, cancellationToken);

            if (student == null)
            {
                return ResponseFactory.Failure<StartQuizResponseDto>(
                    ResponseCodes.NotFound, "Student profile not found.");
            }

            // 2. Quiz must exist and be published (never expose drafts)
            var quiz = await _quizRepo.GetQueryable()
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz == null || quiz.Status != QuizStatus.Published)
            {
                return ResponseFactory.Failure<StartQuizResponseDto>(
                    ResponseCodes.NotFound, "Quiz not found.");
            }

            // 3. Resumption: return existing in_progress attempt for this student + quiz
            var existingAttempt = await _attemptRepo.GetQueryable()
                .FirstOrDefaultAsync(a =>
                    a.StudentId == student.Id &&
                    a.QuizId == request.QuizId &&
                    a.Status == AttemptStatus.InProgress &&
                    !a.IsDeleted, cancellationToken);

            if (existingAttempt != null)
            {
                return ResponseFactory.Failure<StartQuizResponseDto>(
                    ResponseCodes.Conflict,
                    "Attempt already in progress.",
                    new List<string> { existingAttempt.Id.ToString() });
            }

            // 4. Enforce max_attempts (when set)
            var completedAttempts = await _attemptRepo.GetQueryable()
                .CountAsync(a =>
                    a.StudentId == student.Id &&
                    a.QuizId == request.QuizId &&
                    !a.IsDeleted &&
                    (a.Status == AttemptStatus.Submitted ||
                     a.Status == AttemptStatus.Completed ||
                     a.Status == AttemptStatus.TimeOut), cancellationToken);

            if (quiz.MaxAttempts.HasValue && completedAttempts >= quiz.MaxAttempts.Value)
            {
                return ResponseFactory.Failure<StartQuizResponseDto>(
                    "403", "Attempt limit reached");
            }

            // 5. Create the attempt with server-side timing
            var now = DateTime.UtcNow;
            var attempt = new QuizAttempt
            {
                Id = Guid.NewGuid(),
                StudentId = student.Id,
                QuizId = request.QuizId,
                Status = AttemptStatus.InProgress,
                StartTime = now,
                Deadline = now.AddMinutes(quiz.DurationMinutes),
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            };

            await _attemptRepo.AddAsync(attempt);

            // 6. Persist shuffled question order per attempt
            var shuffledQuestions = quiz.Questions
                .Where(q => !q.IsDeleted)
                .OrderBy(q => Guid.NewGuid())
                .ToList();

            var orderIndex = 0;
            foreach (var question in shuffledQuestions)
            {
                await _answerRepo.AddAsync(new AttemptAnswer
                {
                    AttemptId = attempt.Id,
                    QuestionId = question.Id,
                    OrderIndex = orderIndex++,
                    IsDeleted = false,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 7. Return attempt + shuffled questions/options (never correct answers)
            var response = new StartQuizResponseDto
            {
                AttemptId = attempt.Id,
                Deadline = attempt.Deadline,
                Questions = shuffledQuestions.Select((q, idx) => new StartQuizQuestionDto
                {
                    QuestionId = q.Id,
                    QuestionText = q.Text,
                    OrderIndex = idx,
                    Options = q.Options
                        .Where(o => !o.IsDeleted)
                        .OrderBy(o => Guid.NewGuid())
                        .Select((o, oIdx) => new StartQuizOptionDto
                        {
                            OptionId = o.Id,
                            Text = o.Text,
                            OrderIndex = oIdx
                        })
                        .ToList()
                })
                .ToList()
            };

            return ResponseFactory.Success(response, ResponseCodes.Created, "Quiz started successfully.");
        }
    }
}
