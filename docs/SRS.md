# SRS — Examination System (Standalone .NET 8)

Software Requirements Specification for the Examination System backend. This is
a **single ASP.NET Core 8.0 web API** (not a microservices mesh) managing
digital assessments: Diplomas → Quizzes → Questions/Options, with Students
taking timed attempts and Admins managing content lifecycle and analytics.

Adapted from the LMS and E-commerce documentation baselines; domain concepts
changed from learning-management/retail to examination/assessment. All logic
runs in one process with one EF Core `AppDBcontext` (SQL Server), MediatR CQRS
handlers, and cross-cutting middleware.

## 1. Introduction

### 1.1 Purpose

Examination System is a backend platform for authoring, publishing, and
administering timed multiple-choice assessments. It lets Administrators author
Diplomas and Quizzes, validate and publish them, and view analytics; it lets
Students register, verify email via OTP, and take quizzes with shuffled
questions/options, attempt caps, resumption, and deadline enforcement.

### 1.2 Scope

In scope: authentication (register/OTP/login/refresh/forgot-reset), content
lifecycle (Diploma/Quiz create, update, add questions/options, validate,
publish, unpublish), student quiz taking (start/resume, submit, timer, attempt
history), admin attempts/statistics/analytics, and cross-cutting hardening
(correlation ID, exception handling, content-type enforcement, rate limiting,
structured logging, email/SMTP sender seam).

Out of scope: payments, messaging bus, microservices, gateway, Redis/MinIO,
multi-DB/sharding, background job infrastructure beyond the in-process email
sender seam.

### 1.3 Definitions

| Term | Meaning |
|---|---|
| Diploma | Top-level content container holding one or more Quizzes |
| Quiz | Timed multiple-choice assessment with Questions/Options, duration, pass score, optional max attempts |
| Question / Option | A multiple-choice item and its options; exactly one option is correct |
| QuizAttempt | A student's sitting of a Quiz (`InProgress`/`Submitted`/`Completed`/`TimeOut`) with `StartTime`/`Deadline` |
| AttemptAnswer | A student's answer for a question within an attempt; persists shuffled `OrderIndex` and selected option |
| RefreshToken | Opaque token stored SHA-256 hashed, grouped in a `FamilyId`; rotation detects reuse |
| OTP | One-time email code stored hashed (SHA-256), 10-min expiry, max 5 attempts |
| PasswordResetToken | Single-use hashed token, 15-min expiry, delivered by email |
| ApiResponse<T> | Uniform envelope: `Success`, `Code`, `Message`, `Data`, `Errors` |
| CorrelationId | `X-Correlation-ID` propagated per request for tracing |
| NoOpEmailSender / SmtpEmailSender | Dev no-op adapter (logs only) / production MailKit SMTP sender behind `IEmailSender` |

## 2. Functional Requirements

### FR-1 — Authentication & identity lifecycle

- **FR-1.1** Register (`POST /api/auth/register`) with email/password/full name
  creates a `Pending` `ApplicationUser` and provisions an idempotent `Student`
  profile; an OTP is generated (SHA-256 hashed, 10-min expiry, max 5 attempts)
  and delivered via `IEmailSender`.
- **FR-1.2** Email OTP verification (`POST /api/auth/verify-otp`) and resend
  (`POST /api/auth/resend-otp`, plus legacy `POST /api/auth/Genrate-otp`)
  activate the account (`AccountStatus = Active`, `EmailConfirmed = true`).
- **FR-1.3** Login (`POST /api/auth/login`) verifies the password hash, issues
  a 15-minute JWT access token plus a rotating refresh token (7 days, SHA-256
  hashed at rest, reuse-detecting token family), delivered in an httpOnly
  `Secure` `SameSite=Strict` `refreshToken` cookie.
- **FR-1.4** Five failed logins lock the account for 15 minutes; every attempt
  is recorded in `LoginAttempts`.
- **FR-1.5** Refresh (`POST /api/auth/refresh`) reads the refresh cookie,
  rotates the token on every use, and revokes the entire token family if reuse
  of an already-rotated token is detected (`REFRESH_TOKEN_REUSE_DETECTED` → 401).
- **FR-1.6** Forgot/reset password (`POST /api/auth/forgot-password`,
  `POST /api/auth/reset-password`) issues a single-use, hashed, 15-minute reset
  token delivered by email; forgot-password always returns 200 (no email
  enumeration). The raw token is never returned over HTTP.
- **FR-1.7** A `Student` profile is provisioned on registration and on OTP
  activation (idempotent) so the student can start quizzes.

### FR-2 — Content lifecycle (Admin)

- **FR-2.1** Admins create quizzes (`Draft`) linked to a `Diploma` with
  `Title`, `DurationMinutes`, `PassScore` (0–100), optional `MaxAttempts`
  (`POST /api/admin/quizzes`); update them (`PUT /api/admin/quizzes/{id}`).
- **FR-2.2** Admins add questions (`POST /api/admin/quizzes/{quizId}/questions`)
  and update/delete questions (`PUT`/`DELETE /api/admin/questions/{questionId}`);
  each question needs ≥ 2 options and exactly 1 `IsCorrect` option.
- **FR-2.3** Pre-publish validation (`GET /api/admin/quizzes/{id}/validate`)
  checks: ≥ 1 question, every question has ≥ 2 options and exactly 1 correct
  option, `DurationMinutes > 0`, `PassScore` in [0, 100].
- **FR-2.4** Publish (`PATCH /api/admin/quizzes/{id}/publish`) requires
  validation to pass; returns `409` if already published, `422` if invalid,
  `404` if missing.
- **FR-2.5** Unpublish (`PATCH /api/admin/quizzes/{id}/unpublish`) returns the
  quiz to `Draft`; returns `409` if any attempt is `InProgress`.
- **FR-2.6** Diploma lifecycle (`/api/admin/diplomas`): list/get/create/update/
  delete and publish/unpublish (`PATCH .../publish|unpublish`); delete returns
  `409` if enrollments exist; unpublish returns `409` if active enrollments
  exist.

### FR-3 — Student quiz taking

- **FR-3.1** `POST /api/quizzes/{quizId:guid}/start` (`[Authorize]`) resolves
  the caller's student ID from the JWT; returns `404` if the quiz is missing or
  not `Published` (drafts never exposed).
- **FR-3.2** Returns `409` with the existing `attempt_id` if the student has an
  `InProgress` attempt (resumption).
- **FR-3.3** Returns `403` "Attempt limit reached" if `MaxAttempts` is exceeded
  by terminal attempts (`Submitted`/`Completed`/`TimeOut`).
- **FR-3.4** Creates a `QuizAttempt` with `status = InProgress`, server-set
  `StartTime` and `Deadline = StartTime + DurationMinutes`.
- **FR-3.5** Shuffled question + option order per attempt; order persisted via
  `AttemptAnswer.OrderIndex`.
- **FR-3.6** The start response never includes `correct_answer`, `is_correct`,
  or `answer_explanation`. Students submit
  (`POST /api/attempts/{id}/submit`), read remaining time
  (`GET /api/attempts/{id}/timer`), and list/view their own attempts
  (`/api/student/attempts`). Admins list/view attempts
  (`/api/admin/attempts`).

### FR-4 — Admin statistics & analytics

- **FR-4.1** `GET /api/admin/stats` returns
  `{ total_users, active_users_today, total_quizzes, total_attempts,
  avg_pass_rate }` (cached 5 minutes).
- **FR-4.2** `GET /api/admin/analytics?from=&to=&diploma_id=` returns
  `{ pass_rate_by_quiz[], avg_score_by_diploma[], attempts_over_time[],
  top_failed_questions[] }` where `top_failed_questions` has `< 40%` correct
  rate (cached 10 minutes). Returns `200` with empty arrays/zeroes when no data
  matches.

### FR-5 — Platform hardening (cross-cutting)

- **FR-5.1** Structured logging with correlation IDs (`X-Correlation-ID`)
  across controllers, handlers, and services; never logs secrets, passwords,
  OTPs, or tokens.
- **FR-5.2** Rate limiting: 10 req/min per IP on `login`/`register`/
  `verify-otp`/`resend-otp` (429 + `Retry-After`).
- **FR-5.3** `Content-Type: application/json` enforced (415) on write
  endpoints (`POST`/`PUT`/`PATCH`/`DELETE`).
- **FR-5.4** Global exception handling returns `ApiResponse<T>` envelopes; never
  leaks database connection strings or stack traces (detailed messages only in
  Development via `IHostEnvironment.IsDevelopment()`).
- **FR-5.5** `TokenHash` parity: login and refresh store SHA-256 hashed refresh
  tokens consistently; cookie name/attributes match.
- **FR-5.6** Email/SMTP seam: `IEmailSender` with `NoOpEmailSender` (dev) and
  `SmtpEmailSender` (MailKit, production), selected by `Email:Provider`; no
  hardcoded credentials.

## 3. Non-Functional Requirements

| Area | Requirement |
|---|---|
| Security | JWT HS256 (15-min access, 7-day refresh); refresh/OTP/reset tokens hashed (SHA-256) at rest; RBAC via `role` claim (`Admin`/`Student`); refresh token in httpOnly `Secure` `SameSite=Strict` cookie; secrets via config/user secrets (no hardcoded credentials) |
| Rate limiting | In-memory sliding window: auth endpoints 10 req/min per IP (`429` + `Retry-After`) |
| Consistency | EF Core single `AppDBcontext`; soft-delete (`IsDeleted`) on all primary entities with global query filters; `Guid` keys; `DateTime` UTC timestamps |
| Caching | `IMemoryCache`: admin stats 5 min, admin analytics 10 min |
| Observability | Structured logging (`ILogger<T>` message templates, named parameters) with `X-Correlation-ID`; global exception middleware returns `ApiResponse<T>`; no secrets/OTPs/tokens in logs |
| API style | All JSON; `ApiResponse<T>` envelope (`Success`, `Code`, `Message`, `Data`, `Errors`); statuses 200/201/400/401/403/404/409/415/422/429/500; write endpoints require `application/json` (415) |
| Data | One SQL Server database (`AppDBcontext`); Guid PKs; enum statuses as strings; soft-delete on all primary entities; EF Core migrations under `ExamSystem.Infrastructure/Migrations/` |

## 4. Excluded from Scope

- **Payments/subscriptions**: Not part of this system (no Stripe/ledger).
- **Microservices/gateway/Redis/MinIO/message bus**: Single monolith, single SQL
  Server, in-process `IMemoryCache`, direct EF Core access.
- **Background job infrastructure (Hangfire/etc.)**: Email delivery is synchronous
  through `IEmailSender` at request time; no separate worker/queue in this build.
- **Examination content authoring UI**: This is the API/backend only; no SPA.
- **Advanced proctoring/anti-cheating beyond shuffling, attempt caps, and
  server-side timing**: Not in scope.