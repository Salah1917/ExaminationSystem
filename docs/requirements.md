# Examination System — Software Requirements Specification

## Overview

Examination System is a standalone .NET 8 web API for managing digital
assessments. Learning content is organized into **Diplomas**, each containing
one or more **Quizzes**. A Quiz consists of multiple-choice **Questions** with
shuffled **Options**. **Students** register, verify their email via OTP, then
start timed Quiz attempts. **Admins** manage the content lifecycle
(Draft → Publish), validate quizzes before publishing, and view analytics.

All logic runs in a single ASP.NET Core application with one EF Core
`AppDBcontext` (SQL Server). There are no microservices, no message bus, and
no shared database joins across services.

---

## Functional requirements

### FR-1 — Authentication & identity lifecycle

- **FR-1.1** Register with email/password/full name creates a `Pending`
  `ApplicationUser` identity and provisions a `Student` profile (idempotent).
- **FR-1.2** Email OTP verification (`POST /api/auth/verify-otp`,
  `POST /api/auth/resend-otp`) activates the account (`AccountStatus = Active`,
  `EmailConfirmed = true`). OTP codes are stored hashed (SHA-256) with expiry
  (10 minutes) and attempt counting (max 5).
- **FR-1.3** Login verifies the password hash, issues a 15-minute JWT access
  token plus a rotating refresh token (7 days, SHA-256 hashed at rest,
  grouped in a reuse-detecting token family).
- **FR-1.4** Five failed logins lock the account for 15 minutes; every attempt
  is recorded.
- **FR-1.5** Refresh (`POST /api/auth/refresh`) reads the httpOnly refresh
  cookie, rotates the token on every use, and revokes the entire token family
  if reuse of an already-rotated token is detected.
- **FR-1.6** Forgot/reset password issues a single-use, hashed, expiring
  (15-minute) reset token delivered by email (`POST /api/auth/forgot-password`,
  `POST /api/auth/reset-password`).
- **FR-1.7** A `Student` profile record is provisioned on registration and on
  OTP activation (idempotent) so the student can start quizzes.

### FR-2 — Content lifecycle (Admin)

- **FR-2.1** Admins create quizzes (`Draft`) linked to a `Diploma`, with
  `Title`, `DurationMinutes`, `PassScore` (0–100), optional `MaxAttempts`.
- **FR-2.2** Admins add questions and options to a quiz; each question needs
  ≥ 2 options and exactly 1 `IsCorrect` option.
- **FR-2.3** Pre-publish validation (`GET /api/admin/quizzes/{id}/validate`)
  checks: ≥ 1 question, every question has ≥ 2 options and exactly 1 correct
  option, `DurationMinutes > 0`, `PassScore` in [0, 100].
- **FR-2.4** Publish (`PATCH /api/admin/quizzes/{id}/publish`) requires
  validation to pass; returns `409` if already published, `422` if invalid.
- **FR-2.5** Unpublish (`PATCH /api/admin/quizzes/{id}/unpublish`) sets the
  quiz back to `Draft`; returns `409` if any attempt is `InProgress`.
- **FR-2.6** Diploma publish/unpublish (`PATCH /api/admin/diplomas/{id}/publish|unpublish`);
  unpublish returns `409` if active enrollments exist.

### FR-3 — Student quiz taking

- **FR-3.1** `POST /api/quizzes/{quizId}/start` (`[Authorize]`) resolves the
  caller's student ID from the JWT; returns `404` if the quiz is missing or
  not `Published` (drafts never exposed).
- **FR-3.2** Returns `409` with the existing `attempt_id` if the student has
  an `InProgress` attempt (resumption).
- **FR-3.3** Returns `403` "Attempt limit reached" if `MaxAttempts` is
  exceeded by terminal attempts (`Submitted`/`Completed`/`TimeOut`).
- **FR-3.4** Creates a `QuizAttempt` with `status = InProgress`, server-set
  `start_time` and `deadline = start_time + duration_minutes`.
- **FR-3.5** Shuffled question + option order per attempt; order persisted
  via `AttemptAnswer.OrderIndex`.
- **FR-3.6** The response never includes `correct_answer`, `is_correct`, or
  `answer_explanation`.

### FR-4 — Admin statistics & analytics

- **FR-4.1** `GET /api/admin/stats` returns
  `{ total_users, active_users_today, total_quizzes, total_attempts,
  avg_pass_rate }` (cached 5 minutes).
- **FR-4.2** `GET /api/admin/analytics?from=&to=&diploma_id=` returns
  `{ pass_rate_by_quiz[], avg_score_by_diploma[], attempts_over_time[],
  top_failed_questions[] }` where `top_failed_questions` has `< 40%` correct
  rate (cached 10 minutes). Returns `200` with empty arrays/zeroes when no
  data matches.

### FR-5 — Platform hardening (cross-cutting)

- **FR-5.1** Structured logging with correlation IDs (`X-Correlation-ID`)
  across controllers, handlers, and services; never logs secrets, passwords,
  OTPs, or tokens.
- **FR-5.2** Rate limiting: 10 req/min per IP on `login`/`register`/`verify-otp`
  (429 + `Retry-After`).
- **FR-5.3** `Content-Type: application/json` enforced (415) on write
  endpoints (`POST`/`PUT`/`PATCH`/`DELETE`).
- **FR-5.4** Global exception handling returns `ApiResponse<T>` envelopes;
  never leaks database connection strings or stack traces.
- **FR-5.5** `TokenHash` parity: login and refresh store SHA-256 hashed
  refresh tokens consistently; cookie name/attributes match.

---

## Non-functional requirements

| Area | Requirement |
|---|---|
| Security | JWT (HS256, 15-min access token, 7-day refresh); refresh/OTP/reset tokens hashed (SHA-256) at rest; RBAC via `role` claim (`Admin` / `Student`); refresh token in httpOnly `Secure` `SameSite=Strict` cookie; secrets via config/user secrets (no hardcoded credentials) |
| Rate limiting | In-memory sliding window: auth endpoints 10 req/min per IP (`429` + `Retry-After`) |
| Consistency | EF Core single `AppDBcontext`; soft-delete (`IsDeleted`) on all primary entities; `Guid` keys; `DateTime` UTC timestamps |
| Caching | `IMemoryCache`: admin stats 5 min, admin analytics 10 min |
| Observability | Structured logging (`ILogger<T>` message templates) with `X-Correlation-ID`; global exception middleware returns `ApiResponse<T>` |
| API style | All JSON; `ApiResponse<T>` envelope (`Success`, `Code`, `Message`, `Data`, `Errors`); statuses: 200/201/400/401/403/404/409/415/422/429/500 |
| Data | One SQL Server database (`AppDBcontext`); Guid PKs; enum statuses as strings; soft-delete on all primary entities; EF Core migrations |
