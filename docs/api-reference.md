# Examination System — API Reference

Base URL: `https://localhost:5001` (or configured host). All
requests/responses are JSON. Every response uses the `ApiResponse<T>` envelope:

```jsonc
{
  "success": bool,
  "code": "200" | "201" | "400" | "401" | "403" | "404" | "409" | "415" | "422" | "429" | "500",
  "message": string,
  "data": T | null,
  "errors": string[] | null
}
```

Every response carries the `X-Correlation-ID` header (echoed from the request or
auto-generated). Write endpoints (`POST`/`PUT`/`PATCH`/`DELETE`) require
`Content-Type: application/json` (415 otherwise). Auth endpoints are rate
limited to 10 req/min per IP (429 + `Retry-After`).

**Auth columns.** `Public` = no token. `User` = any valid JWT (`[Authorize]`).
`Admin` = JWT with `role=Admin`. Refresh tokens ride an httpOnly
`Secure` `SameSite=Strict` cookie named `refreshToken`.

**Rate tiers (host).** `auth` 10 req/min per IP on
`login`/`register`/`verify-otp`/`resend-otp`. Other endpoints are not rate
limited by the middleware. Every response carries `X-Correlation-ID`; `429` adds
`Retry-After`.

---

## Authentication (`/api/auth`)

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | Public | Register email/password/full name; creates `Pending` identity + `Student` profile; generates + emails OTP (never returns the code) |
| `POST` | `/api/auth/verify-otp` | Public | Verify OTP code; activates account (`AccountStatus=Active`, `EmailConfirmed=true`) |
| `POST` | `/api/auth/resend-otp` | Public | Resend OTP code (rate limited) |
| `POST` | `/api/auth/Genrate-otp` | Public | Legacy OTP-generation endpoint (`GeneratOtpCommand`) |
| `POST` | `/api/auth/login` | Public | Verify password; issue JWT access token (15 min) + rotating refresh token (httpOnly cookie); returns `refreshToken` stripped from body |
| `POST` | `/api/auth/refresh` | Cookie | Rotate refresh token; reuse of revoked token revokes entire family (`401`) |
| `POST` | `/api/auth/forgot-password` | Public | Issue single-use password-reset token delivered by email; always returns 200 (no email enumeration) |
| `POST` | `/api/auth/reset-password` | Public | Reset password using reset token (single-use, 15-min expiry) |

Login failure codes map to: `INVALID_CREDENTIALS` → 401,
`EMAIL_NOT_CONFIRMED`/`ACCOUNT_INACTIVE` → 403,
`ACCOUNT_LOCKED`/`AUTH_TOO_MANY_ATTEMPTS` → 429,
`VALIDATION_ERROR` → 400. Refresh failure codes → 401
(`REFRESH_TOKEN_REUSE_DETECTED`/`INVALID_REFRESH_TOKEN`/
`REFRESH_TOKEN_REVOKED_OR_EXPIRED`) or 403 (`ACCOUNT_INACTIVE`).

---

## Admin — Content lifecycle (`/api/admin`)

### Quizzes (`/api/admin/quizzes`, Admin)

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/admin/quizzes` | Create quiz (`Draft`) linked to a Diploma (`422` invalid, `404` missing diploma) |
| `PUT` | `/api/admin/quizzes/{id}` | Update quiz (`404` missing, `422` invalid) |
| `POST` | `/api/admin/quizzes/{quizId}/questions` | Add a question to a quiz |
| `GET` | `/api/admin/quizzes/{id}/validate` | Pre-publish validation (≥1 question, each ≥2 options + exactly 1 correct, duration > 0, pass score 0–100) |
| `PATCH` | `/api/admin/quizzes/{id}/publish` | Publish quiz (`409` already published, `422` invalid, `404` missing) |
| `PATCH` | `/api/admin/quizzes/{id}/unpublish` | Unpublish quiz to `Draft` (`409` if any attempt `InProgress`) |

### Questions (`/api/admin/questions`, Admin)

| Method | Path | Description |
|---|---|---|
| `PUT` | `/api/admin/questions/{questionId}` | Update a question |
| `DELETE` | `/api/admin/questions/{questionId}` | Delete a question |

### Diplomas (`/api/admin/diplomas`, Admin)

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/admin/diplomas` | List all diplomas |
| `GET` | `/api/admin/diplomas/{id}` | Get a diploma by id (`404` if missing) |
| `POST` | `/api/admin/diplomas/create` | Create diploma (`201` on success, `422` invalid title, `409` title exists) |
| `PUT` | `/api/admin/diplomas/{id}` | Update diploma (`404` missing, `422` invalid title, `409` title exists) |
| `DELETE` | `/api/admin/diplomas/{id}` | Delete diploma (`409` if enrollments exist) |
| `PATCH` | `/api/admin/diplomas/{id}/publish` | Publish diploma (`409` if already published) |
| `PATCH` | `/api/admin/diplomas/{id}/unpublish` | Unpublish diploma (`409` if active enrollments exist) |

---

## Student — Quiz taking (`/api/quizzes`, `/api/attempts`, `/api/student/attempts`)

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/api/quizzes/{quizId:guid}/start` | User | Start/resume attempt; `404` if quiz missing/unpublished; `409` if `InProgress` attempt exists (resume); `403` if max attempts reached; returns attempt + shuffled questions, never correct answers |
| `POST` | `/api/attempts/{id:guid}/submit` | User | Submit an attempt (`404` missing, `409` conflict, `422` validation) |
| `GET` | `/api/attempts/{id:guid}/timer` | User | Get remaining seconds for an attempt |
| `GET` | `/api/student/attempts` | User | List own attempts (`?page=&pageSize=&quizId=&diplomaId=`) |
| `GET` | `/api/student/attempts/{id}` | User | Get own attempt details (`404` if not found) |

Response never includes `correct_answer`, `is_correct`, or `answer_explanation`.

---

## Admin — Attempts (`/api/admin/attempts`, Admin)

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/admin/attempts` | Paged list of attempts (`?page=&pageSize=&quizId=&studentId=&sortBy=&sortDir=`) |
| `GET` | `/api/admin/attempts/{id}` | Get attempt details by id (`404` if missing) |

---

## Exams (`/api/exams`, Public)

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/exams` | Create an exam (legacy scaffold) |
| `GET` | `/api/exams` | List exams (`?pageNumber=&pageSize=`) |

---

## User diplomas (`/api/diplomas`, User)

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/diplomas` | List diplomas for the current user (`?filter` query) |

---

## Admin — Statistics & Analytics (`/api/admin`, Admin)

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/admin/stats` | `{total_users, active_users_today, total_quizzes, total_attempts, avg_pass_rate}` (cached 5 min) |
| `GET` | `/api/admin/analytics` | `{pass_rate_by_quiz, avg_score_by_diploma, attempts_over_time, top_failed_questions}` (`?from=&to=&diploma_id=`, cached 10 min; empty arrays/zeroes if no data) |

---

## Rate limits

| Tier | Scope | Limit | 429 behavior |
|---|---|---|---|
| `auth` | `login`, `register`, `verify-otp`, `resend-otp` | 10 req/min per IP | `429` + `Retry-After` header + `ApiResponse` body |

---

## Status-code catalogue

| Code | Meaning |
|---|---|
| `200` | Success (GET/PUT/PATCH; login/refresh/reset) |
| `201` | Created (diploma create) |
| `400` | Validation error / malformed request |
| `401` | Missing/invalid credentials; refresh reuse/revoked/expired token |
| `403` | Authenticated but forbidden (email not confirmed, account inactive, attempt limit reached) |
| `404` | Entity not found |
| `409` | Conflict (already published, diploma title exists, enrollments exist, in-progress attempt) |
| `415` | Unsupported media type (write endpoint without `application/json`) |
| `422` | Unprocessable (business-rule/validation failure on publish or create) |
| `429` | Rate limit exceeded (auth endpoints, account lockout) |
| `500` | Unhandled exception (safe `ApiResponse<T>` envelope) |