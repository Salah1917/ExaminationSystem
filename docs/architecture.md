# Examination System — Architecture

## Deployment model

Examination System is a **single ASP.NET Core 8.0 application** (not a
microservice mesh). All business logic runs in one process (`ExamSystem.API`),
talking directly to one SQL Server database (`AppDBcontext`). There is no API
gateway, no service mesh, no message bus, and no cross-service SQL joins.

```text
┌─────────────────────────────────────────────────────────────────────┐
│                        ExaminationSystem.API                        │
│  ASP.NET Core 8.0 • .NET 8 • EF Core 8 • SQL Server                 │
│                                                                     │
│  ┌─────────────┐  ┌─────────────────┐  ┌─────────────────────┐   │
│  │ Controllers │  │ Application     │  │ Infrastructure        │   │
│  │ (API layer) │  │ (MediatR CQRS)  │  │ (Identity, EF Core)   │   │
│  └─────────────┘  └─────────────────┘  └─────────────────────┘   │
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │ Cross-cutting: CorrelationId • ExceptionHandling •            │   │
│  │ ContentType • RateLimiting (10 req/min on auth endpoints)   │   │
│  │ Authentication (JWT) → Authorization → Controllers          │   │
│  └─────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
                          │
                          ▼
                 ┌──────────────────┐
                 │  SQL Server      │
                 │  AppDBcontext    │
                 └──────────────────┘
```

## Layer responsibilities

| Layer | Project | Responsibilities |
|---|---|---|
| Presentation | `ExamSystem.API` | REST controllers, JSON `ApiResponse<T>` envelopes, middleware pipeline (correlation ID → exception → content-type → rate-limit → auth → authz → controllers), DI registration, configuration binding |
| Application | `ExamSystem.Application` | CQRS command/record handlers (MediatR), DTOs, domain interfaces (`IEmailSender`, `IOtpService`, `IPasswordResetService`), common responses, validation rules |
| Domain | `ExamSystem.Domain` | Entities (`ApplicationUser`, `Student`, `Diploma`, `Quiz`, `Question`, `Option`, `QuizAttempt`, `RefreshToken`, `PasswordResetToken`, `OtpCode`, `LoginAttempt`), enums, value logic |
| Infrastructure | `ExamSystem.Infrastructure` | EF Core `AppDBcontext` + migrations, Identity (`UserManager<ApplicationUser>`), repositories/services, `IEmailSender` implementations (NoOp / SMTP via MailKit), JWT service, caching |

## Key design decisions

**1. Single database / single context.** One EF Core `AppDBcontext` owns all
tables. Soft-delete (`IsDeleted`) is applied to all primary entities; deleted
rows are filtered globally. `Guid` primary keys; `DateTime` UTC timestamps;
enum statuses stored as strings.

**2. Token security.** Access tokens are short-lived JWTs (15 min). Refresh
tokens are stored SHA-256 hashed (`TokenHash`) — never plaintext — grouped in
reuse-detecting families; replaying a rotated token revokes the whole family.
The refresh token rides an httpOnly `Secure` `SameSite=Strict` cookie.
OTP codes and password-reset tokens are also stored hashed.

**3. Command handlers via MediatR.** Each feature (login, register, OTP,
forgot/reset, start-quiz, publish/unpublish, stats/analytics) is a `record
XxxCommand : IRequest<ApiResponse<...>>` with a matching handler. Controllers
never contain business logic.

**4. Email seam.** `IEmailSender` lives in `Application/Interfaces/Email/`;
two implementations exist in Infrastructure:
- `NoOpEmailSender` (default for dev): logs recipient + subject only, no
  delivery, never logs message bodies.
- `SmtpEmailSender` (MailKit): production SMTP delivery, logs delivery events
  without body content.

  Selection happens in `DependencyInjection` based on `Email:Provider`
  (`NoOp` default, `Smtp` when configured).

**5. Middleware pipeline order (Program.cs):**
1. `CorrelationIdMiddleware` — generates/propagates `X-Correlation-ID`, logs
   structured start/completion
2. `ExceptionHandlingMiddleware` — converts unhandled exceptions to safe
   `ApiResponse<T>` envelopes; no stack traces or connection strings leaked
3. `ContentTypeMiddleware` — 415 on write endpoints without `application/json`
4. `RateLimitingMiddleware` — 10 req/min per IP on `login`/`register`/`verify-otp`
   (429 + `Retry-After`)
5. `UseAuthentication()` → `UseAuthorization()` → `MapControllers()`

**6. Caching.** `IMemoryCache` — admin stats cached 5 minutes; admin analytics
cached 10 minutes.

## Database overview

One SQL Server database (`AppDBcontext`) with tables:

| Entity | Notes |
|---|---|
| `ApplicationUser` | Identity user; `Email`, `Role` (`Admin`/`Student`), `AccountStatus`, `EmailConfirmed`, lockout fields |
| `Student` | Student profile provisioned per user |
| `Diploma` | `Title`, `Description`, `Status` (`Draft`/`Published`) |
| `Quiz` | `Title`, `DurationMinutes`, `PassScore`, `MaxAttempts`, `Status` |
| `Question` | Belongs to a quiz |
| `Option` | `IsCorrect`, belongs to a question |
| `QuizAttempt` | `InProgress`/`Submitted`/`Completed`/`TimeOut`; `StartTime`, `Deadline` |
| `AttemptAnswer` | `OrderIndex` (persisted shuffle), selected option |
| `RefreshToken` | `TokenHash` (SHA-256), `FamilyId`, reuse-detection |
| `OtpCode` | `CodeHash` (SHA-256), expiry, attempt count |
| `PasswordResetToken` | `TokenHash`, single-use, 15-min expiry |
| `LoginAttempt` | Failed-login tracking (max 5 → lockout) |

Migrations live under `ExamSystem.Infrastructure/Migrations/` and are applied
via `dotnet ef database update` / `Add-Migration`. No separate migration
scripts are maintained.

## Observability

Structured logging (`ILogger<T>` with named message-template parameters,
never interpolated secrets/passwords/OTPs/tokens) plus `X-Correlation-ID`
propagation on every request. Unhandled exceptions become `ApiResponse<T>`
500 envelopes; stack traces are suppressed in non-Development environments.