# 07 — Architecture & Topology (C4 Context, Container, Layer Dependency, Runtime Topology)

## C4 Level 1 — System context

```mermaid
flowchart LR
  Student((Student))
  Admin((Administrator))
  SMTPext((SMTP Provider / NoOp in dev))
  Student -->|"HTTPS REST"| SYS[Examination System API<br/>.NET 8 • ASP.NET Core • EF Core 8]
  Admin -->|"HTTPS REST (Admin role)"| SYS
  SYS -->|"SMTP email (OTP / reset)"| SMTPext
```

## C4 Level 2 — Containers (single monolith)

```mermaid
flowchart TB
  subgraph API["ExaminationSystem.API (single process)"]
    subgraph EDGE["Middleware pipeline"]
      CID[CorrelationId<br/>X-Correlation-ID]
      EXC[ExceptionHandling<br/>safe ApiResponse envelope]
      CT[ContentType<br/>415 on write endpoints]
      RL[RateLimiting<br/>10 req/min on auth endpoints]
    end
    subgraph AUTH["Authentication / Authorization"]
      JWT[JWT Bearer<br/>15-min access token]
      RBAC[Role-based<br/>Admin / Student]
    end
    subgraph CTRL["Controllers (API layer)"]
      AC[AuthController]
      QC[QuizAttemptsController]
      AC2[AttemptsController]
      SAC[StudentAttemptsController]
      AAC[AdminAttemptsController]
      AQC[AdminQuizzesController]
      ADC[AdminQuestionsController]
      DD[Admin DiplomasController]
      UD[UserDiplomasController]
      EX[ExamsController]
      ST[AdminStatsController]
    end
    subgraph APP["Application (MediatR CQRS)"]
      LC[Login / Register / OTP handlers]
      PR[Forgot / Reset password handlers]
      SQ[StartQuiz handler]
      SUB[SubmitAttempt / Timer handlers]
      PU[Publish / Unpublish handlers]
      QU[Question handlers]
      DQ[Diploma handlers]
      STH[Stats / Analytics handlers]
    end
    subgraph INF["Infrastructure"]
      EF[EF Core AppDBcontext<br/>SQL Server]
      ID[ASP.NET Core Identity]
      JS[JWT Token Service]
      EM[IEmailSender: NoOp / SMTP (MailKit)]
      CA[IMemoryCache<br/>stats 5m / analytics 10m]
    end
  end
  subgraph DB["SQL Server<br/>AppDBcontext (one database)"]
    DB1[(Tables: Users, Students, Diplomas,<br/>Quizzes, Questions, Options,<br/>QuizAttempts, AttemptAnswers,<br/>RefreshTokens, OtpCodes,<br/>PasswordResetTokens, LoginAttempts, Exams)]
  end

  CID --> EXC --> CT --> RL --> JWT --> RBAC --> CTRL --> APP --> INF --> EF --> DB1
  AC --> LC --> ID
  AC --> PR --> EM
  QC --> SQ
  AC2 --> SUB
  AQC --> PU
  AQC --> QU
  DD --> DQ
  ST --> STH
  INF --> JS --> AUTH
```

## Layer dependency / isolation

```mermaid
flowchart LR
  API[ExamSystem.API<br/>Presentation / Composition Root]
  APP[ExamSystem.Application<br/>CQRS handlers + interfaces]
  DOM[ExamSystem.Domain<br/>Entities / enums]
  INF[ExamSystem.Infrastructure<br/>EF Core / Identity / Email / JWT]
  API --> APP
  API --> INF
  APP --> DOM
  INF --> DOM
  INF --> APP
```

Dependencies point inward: Infrastructure and API depend on Application;
Application depends on Domain. Domain has no project references. Interfaces
(`IEmailSender`, `IOtpService`, `IPasswordResetService`) live in Application and
are implemented in Infrastructure.

## In-process MediatR flow (no event bus)

```mermaid
flowchart LR
  C[Controller] -->|"IMediator.Send(command/query)"| H[Handler]
  H -->|"AppDBcontext"| DB[(SQL Server)]
  H -->|"IEmailSender"| E[NoOp / SMTP]
  H -->|"IMemoryCache"| CA[(Cache)]
  H -->|"RefreshTokenService / JwtTokenService"| T[Token services]
```

## Data flow — one database, one context

All reads and writes go through the single EF Core `AppDBcontext`. No
cross-service joins, no message bus, no separate read models. Caching is
in-process (`IMemoryCache`) for admin stats (5 min) and analytics (10 min).

## Deployment

A single ASP.NET Core 8.0 process (`ExaminationSystem.API`) listening on
configured ports, connected to one SQL Server instance. SMTP is optional —
`NoOpEmailSender` is used in development; `SmtpEmailSender` (MailKit) in
production when `Email:Provider=Smtp`. No Redis/MinIO/gateway in this build.

## DevOps hand-off guide

> Reference for whoever owns deployment/ops. This branch changes no infra files;
> the table below is the contract they must satisfy.

**Images & ports.** The single API process listens on the configured ASP.NET Core
port (default `5000`/`5001` HTTP/HTTPS). No gateway. Direct-debug host port:
`5000` (HTTP) / `5001` (HTTPS).

**Databases.** One SQL Server database (`ExamSystemDb`) created before first boot;
apply EF Core migrations via `dotnet ef database update`
(`ExamSystem.Infrastructure/Migrations/`). Services do **not** auto-migrate.

**Required configuration** (env vars / user secrets, `Section__Key` naming).
Shared: `ConnectionStrings__DefaultConnection`, `Jwt__SecretKey` (≥32 chars),
`Jwt__Issuer=ExamSystem`, `Jwt__Audience=ExamSystemUsers`,
`Jwt__AccessTokenExpiryMinutes=15`. Email adds `Email__Provider`
(`NoOp` default / `Smtp`) and, when `Smtp`,
`Email__Smtp__Host/Port/Username/Password/FromEmail/FromName/UseSsl`.
No Redis/MinIO/Stripe/RabbitMQ keys are required.

**Health & readiness.** This build exposes no dedicated `/health` or `/metrics`
endpoint; liveness/readiness are left to host/load-balancer probes. SMTP is
optional — `NoOpEmailSender` in development; `SmtpEmailSender` (MailKit) in
production when `Email:Provider=Smtp`.