# 06 — Architecture & Topology

## C4 Level 1 — System Context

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
      QC[QuizController]
      ADC[Admin Controller: diplomas, quizzes, stats, analytics]
    end
    subgraph APP["Application (MediatR CQRS)"]
      LC[Login / Register / OTP handlers]
      PR[Forgot / Reset password handlers]
      SQ[StartQuiz handler]
      PU[Publish / Unpublish handlers]
      ST[Stats / Analytics handlers]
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
    DB1[(Tables: Users, Students, Diplomas,<br/>Quizzes, Questions, Options,<br/>QuizAttempts, AttemptAnswers,<br/>RefreshTokens, OtpCodes,<br/>PasswordResetTokens, LoginAttempts)]
  end

  CID --> EXC --> CT --> RL --> JWT --> RBAC --> CTRL --> APP --> INF --> EF --> DB1
  AC --> LC --> ID
  AC --> PR --> EM
  QC --> SQ
  ADC --> PU --> ST
  INF --> JS --> AUTH
```

## Data flow — one database, one context

All reads and writes go through the single EF Core `AppDBcontext`. No
cross-service joins, no message bus, no separate read models. Caching is
in-process (`IMemoryCache`) for admin stats (5 min) and analytics (10 min).

## Deployment

A single ASP.NET Core 8.0 process (`ExaminationSystem.API`) listening on
configured ports, connected to one SQL Server instance. SMTP is optional —
`NoOpEmailSender` is used in development; `SmtpEmailSender` (MailKit) in
production when `Email:Provider=Smtp`.