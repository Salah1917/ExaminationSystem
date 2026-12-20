# 06 — ER & State Machine Diagrams

## Entity-relationship diagram (single `AppDBcontext` SQL Server database)

```mermaid
erDiagram
  APPLICATIONUSERS ||--o{ STUDENTS : provisions
  APPLICATIONUSERS ||--o{ REFRESHTOKENS : owns
  APPLICATIONUSERS ||--o{ PASSWORDRESETTOKENS : owns
  APPLICATIONUSERS ||--o{ LOGINATTEMPTS : generates
  DIPLOMAS ||--o{ QUIZZES : contains
  QUIZZES ||--o{ QUESTIONS : has
  QUESTIONS ||--o{ OPTIONS : has
  QUIZZES ||--o{ QUIZATTEMPTS : attempted_by
  STUDENTS ||--o{ QUIZATTEMPTS : makes
  QUIZATTEMPTS ||--o{ ATTEMPTANSWERS : answers
  ATTEMPTANSWERS }o--|| OPTIONS : selects

  APPLICATIONUSERS {
    guid id PK
    string email UK
    string password_hash
    string full_name
    string role
    string account_status
    bool email_confirmed
    int failed_login_attempts
    datetime lockout_until
    datetime created_at
    bool is_deleted
  }
  STUDENTS {
    guid id PK
    guid user_id FK UK
    string student_number
    datetime created_at
    bool is_deleted
  }
  REFRESHTOKENS {
    guid id PK
    guid user_id FK
    guid family_id
    string token_hash UK
    datetime? revoked_at
    string? revoked_reason
    guid? replaced_by_token_id
    datetime expires_at
    datetime created_at
  }
  OTPCODES {
    guid id PK
    string email
    string code_hash
    string purpose
    int attempt_count
    datetime expires_at
    datetime? consumed_at
  }
  PASSWORDRESETTOKENS {
    guid id PK
    guid user_id FK
    string token_hash UK
    datetime expires_at
    bool is_used
    datetime created_at
    datetime updated_at
  }
  LOGINATTEMPTS {
    guid id PK
    string email
    bool succeeded
    string ip_address
    datetime attempted_at
  }
  DIPLOMAS {
    guid id PK
    string title
    string description
    string status
    datetime created_at
    datetime updated_at
    bool is_deleted
  }
  QUIZZES {
    guid id PK
    guid diploma_id FK
    string title
    int duration_minutes
    int pass_score
    int? max_attempts
    string status
    datetime created_at
    datetime updated_at
    bool is_deleted
  }
  QUESTIONS {
    guid id PK
    guid quiz_id FK
    string title
    string content
    int points
    datetime created_at
    bool is_deleted
  }
  OPTIONS {
    guid id PK
    guid question_id FK
    string content
    bool is_correct
    datetime created_at
    bool is_deleted
  }
  QUIZATTEMPTS {
    guid id PK
    guid quiz_id FK
    guid student_id FK
    string status
    datetime start_time
    datetime deadline
    decimal? score
    bool? passed
    datetime created_at
    datetime updated_at
    bool is_deleted
  }
  ATTEMPTANSWERS {
    guid id PK
    guid attempt_id FK
    guid question_id FK
    guid? selected_option_id FK
    int order_index
    datetime created_at
    bool is_deleted
  }
```

All tables include `IsDeleted` soft-delete with a global EF Core query filter.
Token hashes (`TokenHash`, `CodeHash`) are SHA-256 and stored unique where
applicable. `Exam` is a legacy scaffold (`Id`, `Title`) not on the primary path.

## State machines

### User identity lifecycle

```mermaid
stateDiagram-v2
  [*] --> Pending : register
  Pending --> Active : OTP verified
  Active --> Suspended : admin/suspend
  Active --> Banned : admin/ban
  Suspended --> Active : reinstate
  Suspended --> Banned : ban
  Banned --> Active : reinstate
```

### Quiz content lifecycle (Draft → Published → Draft)

```mermaid
stateDiagram-v2
  [*] --> Draft : create/update
  Draft --> Published : publish validation passed
  Published --> Draft : unpublish (409 if InProgress attempt)
  Draft --> [*] : soft delete
  Published --> [*] : soft delete (blocked if enrollments)
```

### Quiz attempt lifecycle

```mermaid
stateDiagram-v2
  [*] --> InProgress : start/resume
  InProgress --> Submitted : submit
  InProgress --> TimeOut : deadline reached
  Submitted --> Completed : graded
  TimeOut --> Completed : graded
```

### Refresh-token rotation / reuse

```mermaid
stateDiagram-v2
  [*] --> Active : issued (login)
  Active --> Active : rotated (new token, same family)
  Active --> Revoked : reuse detected → revoke family
  Active --> Expired : 7-day elapsed
  Revoked --> [*]
  Expired --> [*]
```

### OTP / password-reset token lifecycle

```mermaid
stateDiagram-v2
  [*] --> Issued : generate (hashed)
  Issued --> Consumed : OTP verified / reset used
  Issued --> Expired : 10-min (OTP) / 15-min (reset) elapsed
  Consumed --> [*]
  Expired --> [*]
```