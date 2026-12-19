# Examination System — Architecture

## Deployment model

Examination System is a **single ASP.NET Core 8.0 application** (not a
microservice mesh). All business logic runs in one process (`ExamSystem.API`),
talking directly to one SQL Server database (`AppDBcontext`). There is no API
gateway, no service mesh, no message bus, no Redis/MinIO, and no cross-service
SQL joins.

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
| Application | `ExamSystem.Application` | CQRS command/record handlers (MediatR), DTOs, domain interfaces (`IEmailSender`, `IOtpService`, `IPasswordResetService`), common responses (`ApiResponse<T>`, `ResponseCodes`), validation rules |
| Domain | `ExamSystem.Domain` | Entities (`ApplicationUser`, `Student`, `Diploma`, `Quiz`, `Question`, `Option`, `QuizAttempt`, `AttemptAnswer`, `RefreshToken`, `PasswordResetToken`, `OtpCode`, `LoginAttempt`, `Exam`), enums, value logic |
| Infrastructure | `ExamSystem.Infrastructure` | EF Core `AppDBcontext` + migrations, Identity (`UserManager<ApplicationUser>`), repositories/services, `IEmailSender` implementations (NoOp / SMTP via MailKit), JWT service, caching |

## Internal communication (in-process)

There is no network boundary between layers. Handlers are invoked via MediatR
(`IMediator.Send`) from controllers; domain services (`OtpService`,
`PasswordResetService`, `RefreshTokenService`, `JwtTokenService`) are
injected directly. Cross-aggregate coordination happens inside a single
`AppDBcontext` unit of work — no outbox/event bus.

| Interaction | Mechanism |
|---|---|
| Controller → feature | MediatR `IRequest<ApiResponse<T>>` |
| Handler → persistence | `AppDBcontext` / repositories |
| Handler → email | `IEmailSender` (NoOp or MailKit SMTP) |
| Handler → tokens/caching | `RefreshTokenService`, `JwtTokenService`, `IMemoryCache` |

## Caching

| Cache | Owner | TTL | Notes |
|---|---|---|---|
| Admin stats | `AdminStatsController` | 5 minutes | `total_users`, `active_users_today`, `total_quizzes`, `total_attempts`, `avg_pass_rate` |
| Admin analytics | `AdminStatsController` | 10 minutes | `pass_rate_by_quiz`, `avg_score_by_diploma`, `attempts_over_time`, `top_failed_questions` |

No Redis is used; caching is in-process `IMemoryCache`.

## Request pipeline (host)

Middleware order in `ExamSystem.API/Program.cs`:

1. `CorrelationIdMiddleware` — assigns/propagates `X-Correlation-ID`, stores in
   `HttpContext.Items`, logs structured start/completion
2. `ExceptionHandlingMiddleware` — converts unhandled exceptions to safe
   `ApiResponse<T>` envelopes; no stack traces / connection strings leaked
   (detailed `ex.Message` only when `IHostEnvironment.IsDevelopment()`)
3. `ContentTypeMiddleware` — 415 on write endpoints without `application/json`
4. `RateLimitingMiddleware` — 10 req/min per IP on `login`/`register`/
   `verify-otp`/`resend-otp` (429 + `Retry-After`)
5. `UseAuthentication()` → `UseAuthorization()` → `MapControllers()`

In Development, Swagger UI is served before the pipeline. `UseHttpsRedirection`
is applied first.

## DevOps hand-off guide

> Reference for whoever owns deployment/ops. This branch changes no infra files;
> the table below is the contract they must satisfy.

**Images & ports.** The single API process listens on the configured ASP.NET Core
port (default `5000`/`5001` HTTP/HTTPS). No gateway. Direct-debug host port:
`5000` (HTTP) / `5001` (HTTPS).

**Databases.** One SQL Server database (`ExamSystemDb`) created before first boot;
apply EF Core migrations via `dotnet ef database update` (migrations live under
`ExamSystem.Infrastructure/Migrations/`). Services do **not** auto-migrate.

**Required configuration** (env vars / user secrets, `Section__Key` naming).
Shared: `ConnectionStrings__DefaultConnection`, `Jwt__SecretKey` (≥32 chars),
`Jwt__Issuer=ExamSystem`, `Jwt__Audience=ExamSystemUsers`,
`Jwt__AccessTokenExpiryMinutes=15`. Email adds
`Email__Provider` (`NoOp` default / `Smtp`) and, when `Smtp`,
`Email__Smtp__Host/Port/Username/Password/FromEmail/FromName/UseSsl`.
**No** Redis/MinIO/Stripe/RabbitMQ keys are required.

**Health & readiness.** This build exposes no dedicated `/health` or `/metrics`
endpoint; liveness/readiness are left to the host/load-balancer probes hitting
any authenticated/public endpoint. SMTP is optional — `NoOpEmailSender` is used
in development; `SmtpEmailSender` (MailKit) in production when
`Email:Provider=Smtp`.

## Observability

Structured logging (`ILogger<T>` with named message-template parameters, never
interpolated secrets/passwords/OTPs/tokens) plus `X-Correlation-ID` propagation
on every request. Unhandled exceptions become `ApiResponse<T>` 500 envelopes;
stack traces are suppressed outside Development (only `ex.Message` is surfaced
there).