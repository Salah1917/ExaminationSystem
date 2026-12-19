# Examination System — Digital Assessment Platform

A standalone .NET 8 web API for managing digital assessments. Learning content is
organized into **Diplomas**, each containing one or more **Quizzes**. A Quiz
consists of multiple-choice **Questions** with shuffled **Options**.
**Students** register, verify their email via OTP, then take timed Quiz
attempts. **Admins** manage the content lifecycle (Draft → Publish), validate
quizzes before publishing, and view analytics.

---

## 🚀 Key Features

### Content Hierarchy
* **Diplomas** contain multiple **Quizzes**.
* **Quizzes** contain multiple-choice **Questions** with shuffled **Options**.
* Questions and answer options are uniquely shuffled for every student attempt
  (order persisted per attempt).

### Secure Quiz Engine
* **Server-side timing:** `StartTime` and `Deadline` set server-side; deadline
  enforcement prevents client-side manipulation.
* **Anti-cheating:** Shuffled question + option order per attempt; response
  never exposes correct answers.
* **Attempt caps:** `MaxAttempts` enforced — returns `403` when exceeded.
* **Resumption:** `409` with existing `attempt_id` if an `InProgress` attempt
  exists (resume after connection loss).

### User Roles & Permissions (RBAC)
* **Admin:** Full control over content lifecycle (Draft/Publish), user
  monitoring, and advanced performance analytics.
* **Student:** Browse published programs, take quizzes, and track personal
  progress.

### Security & Reliability
* **Authentication:** JWT (15-min access token) + rotating refresh token
  (7 days, httpOnly `Secure` `SameSite=Strict` cookie).
* **Token hashing:** Refresh tokens, OTP codes, and password-reset tokens
  stored SHA-256 hashed — never plaintext. Reuse of a rotated refresh token
  revokes the entire token family.
* **OTP email verification:** Account activation via OTP (10 min, max 5
  attempts), delivered through the `IEmailSender` seam.
* **Password reset:** Single-use, hashed, 15-minute reset token delivered by
  email; no email enumeration (forgot-password always returns 200).
* **Rate limiting:** 10 req/min per IP on `login`/`register`/`verify-otp`
  (`429` + `Retry-After`).
* **Content-Type enforcement:** `415` on write endpoints without
  `application/json`.
* **Data integrity:** Soft delete (`IsDeleted`) on all primary entities;
  `Guid` keys; UTC timestamps.
* **Login lockout:** 5 failed logins → 15-minute lockout.

### Content Lifecycle (Admin)
1. **Draft:** Content is being built and invisible to students.
2. **Ready:** Pre-publish validation (≥1 question, each question has ≥2
   options and exactly 1 correct, `DurationMinutes > 0`, `PassScore` 0–100).
3. **Published:** Content becomes live and accessible to students.
4. **Unpublish:** Returns quiz to `Draft`; blocked (`409`) if any attempt is
   `InProgress`. Diploma unpublish blocked (`409`) if active enrollments exist.

### Statistics & Analytics (Admin)
* `GET /api/admin/stats` — `{total_users, active_users_today, total_quizzes,
  total_attempts, avg_pass_rate}` (cached 5 min).
* `GET /api/admin/analytics?from=&to=&diploma_id=` —
  `{pass_rate_by_quiz, avg_score_by_diploma, attempts_over_time,
  top_failed_questions}` (cached 10 min). Returns `200` with empty arrays /
  zeroes when no data matches.

---

## 🛠 Technical Highlights

* **ASP.NET Core 8.0** + **EF Core 8** + **SQL Server** (single `AppDBcontext`).
* **MediatR CQRS** — one command/record + handler per feature; controllers
  contain no business logic.
* **`ApiResponse<T>` envelope** on all responses (`Success`, `Code`,
  `Message`, `Data`, `Errors`).
* **Cross-cutting middleware** (order in `Program.cs`):
  1. `CorrelationIdMiddleware` — `X-Correlation-ID` propagation + structured
     start/completion logging
  2. `ExceptionHandlingMiddleware` — safe `ApiResponse<T>` envelopes; no
     stack traces / connection strings leaked
  3. `ContentTypeMiddleware` — 415 on write endpoints without `application/json`
  4. `RateLimitingMiddleware` — 10 req/min per IP on auth endpoints
  5. `Authentication` → `Authorization` → `MapControllers()`
* **Structured logging** (`ILogger<T>` message templates, named parameters) —
  never logs secrets, passwords, OTPs, or tokens.
* **Email/SMTP seam:** `IEmailSender` in `Application/Interfaces/Email/`;
  `NoOpEmailSender` (dev default, logs recipient+subject only) and
  `SmtpEmailSender` (MailKit, production). Configured via
  `Email:Provider` (`NoOp` default, `Smtp` when configured); credentials from
  appsettings / user secrets — never hardcoded.
* **Migrations:** EF Core migrations under
  `ExamSystem.Infrastructure/Migrations/`; applied via
  `dotnet ef database update`.

---

## 🔄 Content Lifecycle

| Stage | Meaning |
|-------|---------|
| **Draft** | Content being built; invisible to students. |
| **Ready** | Pre-publish validation passed; ready to publish. |
| **Published** | Live and accessible to enrolled students. |
| **Unpublished** | Returned to Draft; blocked if any attempt is `InProgress`. |

---

## 📚 Documentation

Start at [`docs/README.md`](docs/README.md) for navigation. Full index:

| Document | Location |
|----------|----------|
| Documentation index | `docs/README.md` |
| Requirements (functional + NFR) | `docs/requirements.md` |
| Software Requirements Specification (formal) | `docs/SRS.md` |
| Architecture | `docs/architecture.md` |
| Database Schema | `docs/database-schemas.md` |
| API Reference | `docs/api-reference.md` |
| Use Case Diagrams | `docs/diagrams/01-use-case-diagrams.md` |
| Activity & Flow Diagrams | `docs/diagrams/02-activity-and-flow-diagrams.md` |
| Class Diagrams | `docs/diagrams/03-class-diagrams.md` |
| Object Diagrams | `docs/diagrams/04-object-diagrams.md` |
| Sequence Diagrams | `docs/diagrams/05-sequence-diagrams.md` |
| ER & State Machine Diagrams | `docs/diagrams/06-er-and-state-diagrams.md` |
| Architecture & Topology | `docs/diagrams/07-architecture-and-topology.md` |

---

## 📄 License

MIT License — see `LICENSE` for details.