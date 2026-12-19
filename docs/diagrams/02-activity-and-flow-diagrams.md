# 02 — Activity & Flow Diagrams

## Student quiz start / resume flow

```mermaid
flowchart TD
  A[Student calls POST /api/quizzes/{quizId}/start] --> B{Quiz exists?}
  B -->|no| C[404 Quiz not found]
  B -->|yes| D{Quiz is Published?}
  D -->|no| E[404 Draft quizzes never exposed]
  D -->|yes| F{Existing InProgress attempt?}
  F -->|yes| G[Return 409 with existing attempt_id — resume]
  F -->|no| H{MaxAttempts exceeded?}
  H -->|yes| I[403 Attempt limit reached]
  H -->|no| J[Create QuizAttempt: InProgress, StartTime=now, Deadline=now+duration]
  J --> K[Persist shuffled question + option order (AttemptAnswer.OrderIndex)]
  K --> L[Return 201 attempt_id, start_time, deadline — NO correct answers]
```

## Admin publish flow (with pre-publish validation)

```mermaid
flowchart TD
  A[Admin PATCH /api/admin/quizzes/{id}/publish] --> B{Quiz exists?}
  B -->|no| C[404]
  B -->|yes| D{Status == Draft?}
  D -->|no| E[409 Already published]
  D -->|yes| F[Run pre-publish validation]
  F -->|invalid| G[422: ≥1 question; each ≥2 options + exactly 1 correct; duration>0; pass 0–100]
  F -->|valid| H[Set Status = Published]
  H --> I[200 Quiz published]
```

## Auth: register → OTP → login → refresh rotation → reuse revocation

```mermaid
flowchart TD
  A[POST /api/auth/register] --> B[Create Pending user + Student profile]
  B --> C[Generate OTP, store CodeHash, send via email (IEmailSender)]
  C --> D[POST /api/auth/verify-otp]
  D --> E[Verify OTP hash; activate account; EmailConfirmed=true]
  E --> F[POST /api/auth/login]
  F --> G[Verify password hash; issue JWT (15min) + refresh token cookie]
  G --> H[POST /api/auth/refresh (cookie)]
  H --> I[Rotate refresh token; new TokenHash, same FamilyId]
  rect rgb(255,230,230)
    J[Attacker replays old refresh token] --> K[Token already revoked → reuse detected]
    K --> L[Revoke entire token family]
    L --> M[401 Unauthorized]
  end
```

## Forgot / reset password flow

```mermaid
flowchart TD
  A[POST /api/auth/forgot-password (email)] --> B{User exists?}
  B -->|no| C[Return 200 anyway — no email enumeration]
  B -->|yes| D[Generate single-use reset token, hash (SHA-256), 15-min expiry]
  D --> E[Send reset token via email (IEmailSender)]
  E --> F[Return 200 — token never in HTTP response]
  F --> G[POST /api/auth/reset-password (email, token, newPassword)]
  G --> H[Validate token hash + expiry + single-use]
  H -->|invalid| I[400]
  H -->|valid| J[Set new password hash; mark token used]
  J --> K[200 Password reset]
```