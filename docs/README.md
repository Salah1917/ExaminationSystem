# Examination System — Documentation

Welcome to the ExaminationSystem documentation. This is a standalone .NET 8 web
API for managing digital assessments: **Diplomas** → **Quizzes** → **Questions**
/ **Options**, with **Students** taking timed attempts and **Admins** managing
the content lifecycle (Draft → Publish) and viewing analytics.

All logic runs in a single ASP.NET Core 8.0 application (`ExamSystem.API`) with
one EF Core `AppDBcontext` (SQL Server), MediatR CQRS handlers, and a set of
cross-cutting middleware (correlation ID, exception handling, content-type
enforcement, and rate limiting).

## Navigation by task

| I want to… | Read |
|---|---|
| Understand what the system must do (requirements) | [`requirements.md`](requirements.md) and [`SRS.md`](SRS.md) |
| Understand how it is structured (layers, middleware, email seam, caching) | [`architecture.md`](architecture.md) |
| Know the data model (single `AppDBcontext`, tables, security properties) | [`database-schemas.md`](database-schemas.md) |
| Call the API (endpoints, envelopes, status codes, rate limits) | [`api-reference.md`](api-reference.md) |
| See visual designs (use cases, flows, classes, objects, sequences, ER/state, topology) | [`diagrams/`](diagrams/) |

## Document index

### Core references

| Document | Purpose |
|---|---|
| [`requirements.md`](requirements.md) | Functional requirements (FR-1…FR-5) and non-functional requirements table |
| [`SRS.md`](SRS.md) | Formal Software Requirements Specification: Introduction (Purpose/Scope/Definitions), functional requirements, non-functional requirements, and excluded-from-scope |
| [`architecture.md`](architecture.md) | Deployment model, layer responsibilities, key design decisions (single DB, token security, MediatR, email seam, middleware order, caching), database overview, observability |
| [`database-schemas.md`](database-schemas.md) | Single-SQL-Server schema: per-domain tables, indexes/uniques, security properties (SHA-256 hashing, token families, lockout) |
| [`api-reference.md`](api-reference.md) | `ApiResponse<T>` envelope, per-endpoint reference (auth, admin content lifecycle, student quiz taking, attempts, exams, diplomas, stats/analytics), rate limits, status-code catalogue |

### Diagrams (`docs/diagrams/`)

| Diagram | Covers |
|---|---|
| [`01-use-case-diagrams.md`](diagrams/01-use-case-diagrams.md) | Actors (guest, student, admin) and use cases; external actors (SMTP/NoOp) |
| [`02-activity-and-flow-diagrams.md`](diagrams/02-activity-and-flow-diagrams.md) | Quiz start/resume, admin publish with validation, auth register→OTP→login→refresh→reuse, forgot/reset, request pipeline |
| [`03-class-diagrams.md`](diagrams/03-class-diagrams.md) | Domain entities, infrastructure services, middleware; shared building blocks |
| [`04-object-diagrams.md`](diagrams/04-object-diagrams.md) | Runtime snapshots (pending registration, published quiz with in-progress attempt + shuffled answers, refresh-token family reuse, stats cache) |
| [`05-sequence-diagrams.md`](diagrams/05-sequence-diagrams.md) | Auth register/OTP/login/refresh/reuse, forgot/reset, start/resume attempt, publish validation, stats/analytics caching |
| [`06-er-and-state-diagrams.md`](diagrams/06-er-and-state-diagrams.md) | ER diagram for the single `AppDBcontext` + state machines (user identity, quiz attempt, refresh-token rotation/reuse, quiz content lifecycle) |
| [`07-architecture-and-topology.md`](diagrams/07-architecture-and-topology.md) | C4 context + container diagrams, layer dependency, in-process MediatR flow, data flow, deployment, DevOps hand-off |

## Conventions

- **Status codes** follow the `ApiResponse<T>` envelope (`success`, `code`,
  `message`, `data`, `errors`). Write endpoints require
  `Content-Type: application/json` (else `415`).
- **Auth** is JWT bearer; the refresh token rides an httpOnly
  `Secure` `SameSite=Strict` cookie named `refreshToken`.
- **Tokens** (refresh, OTP, password-reset) are stored SHA-256 hashed; refresh
  tokens are grouped in reuse-detecting families.
- **Money/precision** is not applicable (no payments in this system); scores are
  `decimal?` and pass/fail is `bool?`.
- All timestamps are UTC; entities use soft-delete (`IsDeleted`) with a global
  EF Core query filter.

## Getting started

1. Configure `ConnectionStrings:DefaultConnection` and `Jwt:*` (user secrets or
   environment variables — never commit secrets).
2. Apply EF Core migrations: `dotnet ef database update` (from the
   `ExamSystem.Infrastructure` project, or via the API project's design-time
   factory).
3. Run the API (`dotnet run` on `ExamSystem.API`). In Development, SMTP defaults
   to `Email:Provider=NoOp` (logged only); set `Email:Provider=Smtp` plus
   `Email:Smtp:*` to send real email.