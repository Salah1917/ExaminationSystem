# Examination System — API Reference

Base URL: `https://localhost:5001` (or configured host).
All requests/responses are JSON. Every response uses the `ApiResponse<T>`
envelope:

```jsonc
{
  "success": bool,
  "code": "200" | "201" | "400" | "401" | "403" | "404" | "409" | "415" | "422" | "429" | "500",
  "message": string,
  "data": T | null,
  "errors": string[] | null
}
```

Every response carries the `X-Correlation-ID` header (echoed from the request
or auto-generated). Write endpoints (`POST`/`PUT`/`PATCH`/`DELETE`) require
`Content-Type: application/json` (415 otherwise). Auth endpoints are rate
limited to 10 req/min per IP (429 + `Retry-After`).

---

## Authentication (`/api/auth`)

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | None | Register email/password/full name; creates `Pending` identity + `Student` profile; sends OTP via email |
| `POST` | `/api/auth/verify-otp` | None | Verify OTP code; activates account |
| `POST` | `/api/auth/resend-otp` | None | Resend OTP code (rate limited) |
| `POST` | `/api/auth/login` | None | Verify password; issue JWT access token (15 min) + rotating refresh token (httpOnly cookie) |
| `POST` | `/api/auth/refresh` | Cookie | Rotate refresh token; reuse of revoked token revokes entire family |
| `POST` | `/api/auth/forgot-password` | None | Issue single-use password-reset token delivered by email; always returns 200 (no email enumeration) |
| `POST` | `/api/auth/reset-password` | None | Reset password using reset token (single-use, 15-min expiry) |

---

## Admin — Content Lifecycle (`/api/admin`)

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/api/admin/quizzes` | Admin | Create quiz (`Draft`) linked to a Diploma |
| `PATCH` | `/api/admin/quizzes/{id}/publish` | Admin | Publish quiz; requires pre-publish validation (422 if invalid, 409 if already published) |
| `PATCH` | `/api/admin/quizzes/{id}/unpublish` | Admin | Unpublish quiz to `Draft` (409 if any attempt is `InProgress`) |
| `GET` | `/api/admin/quizzes/{id}/validate` | Admin | Pre-publish validation (≥1 question, each ≥2 options + exactly 1 correct, duration > 0, pass score 0–100) |
| `PATCH` | `/api/admin/diplomas/{id}/publish` | Admin | Publish Diploma |
| `PATCH` | `/api/admin/diplomas/{id}/unpublish` | Admin | Unpublish Diploma (409 if active enrollments exist) |

---

## Student — Quiz Taking (`/api/quizzes`)

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/api/quizzes/{quizId}/start` | Student | Start/resume attempt; `404` if quiz missing/unpublished; `409` if `InProgress` attempt exists (resume); `403` if max attempts reached |
| `GET` | `/api/quizzes/{quizId}/attempts` | Student | List own attempts |

Response never includes `correct_answer`, `is_correct`, or `answer_explanation`.

---

## Admin — Statistics & Analytics (`/api/admin`)

| Method | Path | Auth | Description |
|---|---|---|---|
| `GET` | `/api/admin/stats` | Admin | `{total_users, active_users_today, total_quizzes, total_attempts, avg_pass_rate}` (cached 5 min) |
| `GET` | `/api/admin/analytics?from=&to=&diploma_id=` | Admin | `{pass_rate_by_quiz, avg_score_by_diploma, attempts_over_time, top_failed_questions}` (cached 10 min) |

---

## Rate limits

| Tier | Scope | Limit | 429 behavior |
|---|---|---|---|
| `auth` | `login`, `register`, `verify-otp`, `resend-otp` | 10 req/min per IP | `429` + `Retry-After` header + `ApiResponse` body |