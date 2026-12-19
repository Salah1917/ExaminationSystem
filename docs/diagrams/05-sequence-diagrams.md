# 05 — Sequence Diagrams

## Auth: register → OTP → login → refresh rotation → reuse revocation

```mermaid
sequenceDiagram
  participant U as Student
  participant API as ExaminationSystem.API
  participant H as AuthController
  participant M as Login/Register CommandHandler
  participant S as OtpService / PasswordResetService
  participant DB as AppDBcontext (SQL Server)
  participant E as IEmailSender (NoOp / SMTP)

  U->>API: POST /api/auth/register (email, password, fullName)
  API->>H: forward
  H->>M: create Pending user + Student profile
  M->>DB: insert (hashed password)
  M->>S: GenerateAndSendOtpAsync(email)
  S->>S: generate OTP, hash (SHA-256), store
  S->>E: SendEmailAsync(email, "OTP", body)
  E-->>S: delivered (NoOp: logged only)
  S-->>M: success
  M-->>H: 200 (OTP never in response)
  H-->>U: 200

  U->>API: POST /api/auth/verify-otp (email, code)
  API->>H: forward
  H->>M: VerifyOtpAsync
  M->>S: verify code hash + expiry + attempts
  S->>DB: mark consumed, set AccountStatus=Active, EmailConfirmed=true
  M-->>H: 200
  H-->>U: 200

  U->>API: POST /api/auth/login (email, password)
  API->>H: forward
  H->>M: verify password hash
  M->>DB: check lockout (5 failures → 15 min)
  M->>S: SaveRefreshTokenAsync (TokenHash = SHA-256)
  M-->>H: JWT (15 min) + refresh token cookie
  H-->>U: 200 (token in httpOnly cookie, never in body)

  U->>API: POST /api/auth/refresh (httpOnly cookie)
  API->>H: forward
  H->>M: RotateRefreshTokenAsync
  M->>S: revoke old, issue new in same FamilyId
  M-->>H: new JWT + new refresh cookie
  H-->>U: 200

  rect rgb(255,230,230)
    U->>API: POST /api/auth/refresh (replayed old token)
    API->>H: forward
    H->>M: token already revoked → reuse detected
    M->>S: revoke entire token family
    M-->>H: 401
    H-->>U: 401
  end
```

## Forgot / reset password

```mermaid
sequenceDiagram
  participant U as Student
  participant API as ExaminationSystem.API
  participant H as ForgotPassword/ResetPassword CommandHandler
  participant S as PasswordResetService
  participant DB as AppDBcontext
  participant E as IEmailSender

  U->>API: POST /api/auth/forgot-password (email)
  API->>H: forward
  H->>S: GenerateResetTokenAsync(email)
  S->>DB: find user (always returns 200 — no enumeration)
  alt user exists
    S->>S: generate token, hash (SHA-256), 15-min expiry, single-use
    S->>DB: insert PasswordResetToken
    S->>E: SendEmailAsync(email, "Password Reset", body with token)
    E-->>S: delivered (NoOp: logged only)
  end
  S-->>H: success (token never returned)
  H-->>U: 200

  U->>API: POST /api/auth/reset-password (email, token, newPassword)
  API->>H: forward
  H->>S: ResetPasswordAsync
  S->>DB: validate token hash + expiry + not used
  alt valid
    S->>DB: set new password hash; mark token used
    S-->>H: success
    H-->>U: 200
  else invalid
    S-->>H: error
    H-->>U: 400
  end
```

## Student: start / resume quiz attempt

```mermaid
sequenceDiagram
  participant S as Student
  participant API as ExaminationSystem.API
  participant H as StartQuizCommandHandler
  participant DB as AppDBcontext

  S->>API: POST /api/quizzes/{quizId}/start (JWT)
  API->>H: resolve studentId from JWT
  H->>DB: quiz exists AND Status=Published?
  alt no
    H-->>API: 404
    API-->>S: 404
  else yes
    H->>DB: existing InProgress attempt for student?
    alt yes
      H-->>API: 409 + existing attempt_id
      API-->>S: 409 (resume)
    else no
      H->>DB: terminal attempts ≥ MaxAttempts?
      alt yes
        H-->>API: 403 attempt limit reached
        API-->>S: 403
      else no
        H->>DB: create QuizAttempt (InProgress, StartTime, Deadline)
        H->>DB: persist shuffled question/option order (OrderIndex)
        H-->>API: 201 attempt_id, start_time, deadline
        API-->>S: 201 (NO correct answers in body)
      end
    end
  end
```

## Admin: publish quiz with pre-publish validation

```mermaid
sequenceDiagram
  participant A as Admin
  participant API as ExaminationSystem.API
  participant H as PublishCommandHandler
  participant V as QuizValidator
  participant DB as AppDBcontext

  A->>API: PATCH /api/admin/quizzes/{id}/publish (JWT: Admin)
  API->>H: forward
  H->>DB: quiz exists AND Status=Draft?
  alt no
    H-->>API: 404 / 409 already published
    API-->>A: 404/409
  else yes
    H->>V: validate (questions, options, correct, duration, pass score)
    alt invalid
      V-->>H: validation errors
      H-->>API: 422
      API-->>A: 422
    else valid
      H->>DB: set Status=Published
      H-->>API: 200
      API-->>A: 200 quiz published
    end
  end
```

## Admin: stats & analytics (cached)

```mermaid
sequenceDiagram
  participant A as Admin
  participant API as ExaminationSystem.API
  participant C as IMemoryCache
  participant DB as AppDBcontext

  A->>API: GET /api/admin/stats (JWT: Admin)
  API->>C: check cache (5 min)
  alt hit
    C-->>API: cached stats
    API-->>A: 200
  else miss
    API->>DB: aggregate counts + avg pass rate
    DB-->>API: raw stats
    API->>C: store (5 min TTL)
    API-->>A: 200
  end

  A->>API: GET /api/admin/analytics?from=&to=&diploma_id= (JWT: Admin)
  API->>C: check cache (10 min)
  alt hit
    C-->>API: cached analytics
    API-->>A: 200
  else miss
    API->>DB: pass_rate_by_quiz, avg_score_by_diploma, attempts_over_time, top_failed_questions
    DB-->>API: raw analytics
    API->>C: store (10 min TTL)
    API-->>A: 200 (empty arrays / zeroes if no data)
  end
```