# Examination System — Database Schema

Single SQL Server database owned by one EF Core `AppDBcontext`. Conventions:
`Guid` primary keys; `DateTime` UTC timestamps; enum statuses stored as strings;
soft-delete (`IsDeleted`) on all primary entities with global query filters.
Migrations live under `ExamSystem.Infrastructure/Migrations/` and are applied via
`dotnet ef database update`.

## Auth & identity (`ApplicationUser`, `Student`, tokens, attempts)

| Table | Key columns |
|---|---|
| `AspNetUsers` (ApplicationUser) | `Id` PK (Guid), `Email` unique, `PasswordHash`, `FullName`, `Role` (`Admin`/`Student`), `AccountStatus` (`Pending`/`Active`/`Suspended`), `EmailConfirmed`, `FailedLoginAttempts`, `LockoutUntil?`, `CreatedAt`, `UpdatedAt`, `IsDeleted` |
| `Students` | `Id` PK (Guid), `UserId` FK unique → `AspNetUsers`, `StudentNumber?`, `CreatedAt`, `IsDeleted` |
| `RefreshTokens` | `Id` PK (Guid), `UserId` FK → `AspNetUsers`, `FamilyId` (Guid), `TokenHash` unique (SHA-256), `RevokedAt?`, `RevokedReason?`, `ReplacedByTokenId?`, `ExpiresAt`, `CreatedAt` |
| `OtpCodes` | `Id` PK (Guid), `Email`, `CodeHash` (SHA-256), `Purpose`, `AttemptCount`, `ExpiresAt`, `ConsumedAt?`, `CreatedAt` |
| `PasswordResetTokens` | `Id` PK (Guid), `UserId` FK → `AspNetUsers`, `TokenHash` unique (SHA-256), `ExpiresAt`, `IsUsed`, `CreatedAt`, `UpdatedAt` |
| `LoginAttempts` | `Id` PK (Guid), `Email`, `Succeeded`, `IpAddress?`, `AttemptedAt` |

## Content (`Diploma`, `Quiz`, `Question`, `Option`)

| Table | Key columns |
|---|---|
| `Diplomas` | `Id` PK (Guid), `Title`, `Description`, `Status` (`Draft`/`Published`), `CreatedAt`, `UpdatedAt`, `IsDeleted` |
| `Quizzes` | `Id` PK (Guid), `DiplomaId` FK, `Title`, `DurationMinutes`, `PassScore` (0–100), `MaxAttempts?`, `Status` (`Draft`/`Published`), `CreatedAt`, `UpdatedAt`, `IsDeleted` |
| `Questions` | `Id` PK (Guid), `QuizId` FK, `Title`, `Content`, `Points`, `CreatedAt`, `IsDeleted` |
| `Options` | `Id` PK (Guid), `QuestionId` FK, `Content`, `IsCorrect`, `CreatedAt`, `IsDeleted` |

## Attempts (`QuizAttempt`, `AttemptAnswer`)

| Table | Key columns |
|---|---|
| `QuizAttempts` | `Id` PK (Guid), `QuizId` FK, `StudentId` FK, `Status` (`InProgress`/`Submitted`/`Completed`/`TimeOut`), `StartTime`, `Deadline`, `Score?`, `Passed?`, `CreatedAt`, `UpdatedAt`, `IsDeleted` |
| `AttemptAnswers` | `Id` PK (Guid), `AttemptId` FK, `QuestionId` FK, `SelectedOptionId?`, `OrderIndex` (persisted shuffle), `CreatedAt`, `IsDeleted` |

## Exams (legacy)

| Table | Key columns |
|---|---|
| `Exams` | `Id` PK (Guid), `Title`, timestamps (legacy/exam scaffold; not on the primary assessment path) |

## Indexes & uniqueness

- `AspNetUsers.Email` unique.
- `RefreshTokens.TokenHash` unique; index on `UserId` and `FamilyId`.
- `PasswordResetTokens.TokenHash` unique.
- `Students.UserId` unique (one profile per user).
- `AttemptAnswers.OrderIndex` persisted per attempt to preserve shuffle order.

## Security properties

- Refresh tokens, OTP codes, and password-reset tokens are stored **SHA-256
  hashed** (`TokenHash`/`CodeHash`) — never plaintext.
- Refresh tokens are grouped in `FamilyId`; replaying an already-rotated token
  revokes the whole family (`RevokedReason = reuse_detected`).
- `TokenHash` has a unique index to prevent duplicate active tokens.
- Login attempts track failures; 5 failures → 15-minute lockout.

## Caching (in-process, not persistent)

| Key pattern | Store | TTL | Owner / notes |
|---|---|---|---|
| `admin:stats` | `IMemoryCache` | 5 min | Admin stats aggregate; invalidated on data change/recomputed on TTL |
| `admin:analytics` | `IMemoryCache` | 10 min | Admin analytics aggregate; optional `from`/`to`/`diploma_id` scoping |