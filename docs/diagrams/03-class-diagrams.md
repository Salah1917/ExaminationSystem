# 03 — UML Class Diagrams

## Core domain entities (`ExamSystem.Domain`)

```mermaid
classDiagram
  class ApplicationUser {
    +Guid Id
    +string Email
    +string PasswordHash
    +string FullName
    +string Role
    +string AccountStatus
    +bool EmailConfirmed
    +int FailedLoginAttempts
    +DateTime? LockoutUntil
    +DateTime CreatedAt
    +bool IsDeleted
  }
  class Student {
    +Guid Id
    +Guid UserId
    +ApplicationUser User
    +string? StudentNumber
    +DateTime CreatedAt
    +bool IsDeleted
  }
  class Diploma {
    +Guid Id
    +string Title
    +string? Description
    +DiplomaStatus Status
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +bool IsDeleted
  }
  class Quiz {
    +Guid Id
    +Guid DiplomaId
    +string Title
    +int DurationMinutes
    +int PassScore
    +int? MaxAttempts
    +QuizStatus Status
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +bool IsDeleted
  }
  class Question {
    +Guid Id
    +Guid QuizId
    +string Title
    +string Content
    +int Points
    +DateTime CreatedAt
    +bool IsDeleted
  }
  class Option {
    +Guid Id
    +Guid QuestionId
    +string Content
    +bool IsCorrect
    +DateTime CreatedAt
    +bool IsDeleted
  }
  class QuizAttempt {
    +Guid Id
    +Guid QuizId
    +Guid StudentId
    +AttemptStatus Status
    +DateTime StartTime
    +DateTime Deadline
    +decimal? Score
    +bool? Passed
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +bool IsDeleted
  }
  class AttemptAnswer {
    +Guid Id
    +Guid AttemptId
    +Guid QuestionId
    +Guid? SelectedOptionId
    +int OrderIndex
    +DateTime CreatedAt
    +bool IsDeleted
  }
  class RefreshToken {
    +Guid Id
    +Guid UserId
    +Guid FamilyId
    +string TokenHash
    +DateTime? RevokedAt
    +string? RevokedReason
    +Guid? ReplacedByTokenId
    +DateTime ExpiresAt
    +DateTime CreatedAt
  }
  class OtpCode {
    +Guid Id
    +string Email
    +string CodeHash
    +string Purpose
    +int AttemptCount
    +DateTime ExpiresAt
    +DateTime? ConsumedAt
  }
  class PasswordResetToken {
    +Guid Id
    +Guid UserId
    +string TokenHash
    +DateTime ExpiresAt
    +bool IsUsed
    +DateTime CreatedAt
    +DateTime UpdatedAt
  }
  class LoginAttempt {
    +Guid Id
    +string Email
    +bool Succeeded
    +string? IpAddress
    +DateTime AttemptedAt
  }

  ApplicationUser "1" --> "1" Student : provisions
  Diploma "1" --> "*" Quiz : contains
  Quiz "1" --> "*" Question : has
  Question "1" --> "*" Option : has
  Quiz "1" --> "*" QuizAttempt : attempts
  Student "1" --> "*" QuizAttempt : makes
  QuizAttempt "1" --> "*" AttemptAnswer : answers
  ApplicationUser "1" --> "*" RefreshToken : owns
  ApplicationUser "1" --> "*" PasswordResetToken : owns
```

## Infrastructure services (`ExamSystem.Infrastructure`)

```mermaid
classDiagram
  class AppDBcontext {
    +DbSet<ApplicationUser> Users
    +DbSet<Student> Students
    +DbSet<Diploma> Diplomas
    +DbSet<Quiz> Quizzes
    +DbSet<Question> Questions
    +DbSet<Option> Options
    +DbSet<QuizAttempt> QuizAttempts
    +DbSet<AttemptAnswer> AttemptAnswers
    +DbSet<RefreshToken> RefreshTokens
    +DbSet<OtpCode> OtpCodes
    +DbSet<PasswordResetToken> PasswordResetTokens
    +DbSet<LoginAttempt> LoginAttempts
  }
  class UserManager<ApplicationUser> {
    +FindByEmailAsync(email)
    +CreateAsync(user, password)
    +CheckPasswordAsync(user, password)
  }
  class OtpService {
    +GenerateAndSendOtpAsync(input)
    +VerifyOtpAsync(input)
  }
  class PasswordResetService {
    +GenerateResetTokenAsync(email)
    +ResetPasswordAsync(email, token, newPassword)
    +ValidateResetTokenAsync(email, token)
  }
  class RefreshTokenService {
    +SaveRefreshTokenAsync(user, token, ip)
    +RotateRefreshTokenAsync(token)
    +RevokeTokenAsync(token)
  }
  class JwtTokenService {
    +GenerateAccessToken(user)
    +GenerateRefreshToken()
  }
  class SmtpEmailSender {
    +SendEmailAsync(to, subject, body, isHtml, ct)
  }
  class NoOpEmailSender {
    +SendEmailAsync(to, subject, body, isHtml, ct)
  }
  class IEmailSender {
    <<interface>>
    +SendEmailAsync(to, subject, body, isHtml, ct)
  }

  AppDBcontext --> UserManager
  OtpService --> IEmailSender
  PasswordResetService --> IEmailSender
  RefreshTokenService --> JwtTokenService
  SmtpEmailSender ..|> IEmailSender
  NoOpEmailSender ..|> IEmailSender
```

## Cross-cutting middleware (`ExamSystem.API/Middleware`)

```mermaid
classDiagram
  class CorrelationIdMiddleware {
    +InvokeAsync(context, next)
  }
  class ExceptionHandlingMiddleware {
    -IHostEnvironment _environment
    +InvokeAsync(context, next)
  }
  class ContentTypeMiddleware {
    +InvokeAsync(context, next)
  }
  class RateLimitingMiddleware {
    +InvokeAsync(context, next)
  }
  class RequestDelegate

  CorrelationIdMiddleware --> RequestDelegate : wraps
  ExceptionHandlingMiddleware --> RequestDelegate : wraps
  ContentTypeMiddleware --> RequestDelegate : wraps
  RateLimitingMiddleware --> RequestDelegate : wraps
  CorrelationIdMiddleware ..> ExceptionHandlingMiddleware : outer
  ExceptionHandlingMiddleware ..> ContentTypeMiddleware : next
  ContentTypeMiddleware ..> RateLimitingMiddleware : next
  RateLimitingMiddleware ..> Authentication : next
  ExceptionHandlingMiddleware ..> IHostEnvironment : IsDevelopment()
```

## Shared building blocks

```mermaid
classDiagram
  class ApiResponse~T~ {
    +bool Success
    +string Code
    +string Message
    +T Data
    +List~string~ Errors
  }
  class ResponseFactory {
    +Success~T~()
    +Failure~T~(code, message, errors)
  }
  class ResponseCodes {
    +string NotFound
    +string Conflict
    +string ValidationFailed
  }
  class IEmailSender {
    <<interface>>
    +SendEmailAsync(to, subject, body, isHtml, ct)
  }
  class NoOpEmailSender
  class SmtpEmailSender
  NoOpEmailSender ..|> IEmailSender
  SmtpEmailSender ..|> IEmailSender
  ResponseFactory ..> ApiResponse : builds
  ResponseCodes : 404/409/422 markers
```