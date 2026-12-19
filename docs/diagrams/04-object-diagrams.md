# 04 — UML Object Diagrams

Concrete runtime snapshots (values illustrative, shapes exact). All data lives in
the single `AppDBcontext` (SQL Server); objects are in-memory/EF-tracked
instances, not separate databases.

## 1. Pending registration with OTP

```mermaid
flowchart LR
  subgraph AppDBcontext
    U["ApplicationUser id=u_1<br/>email=user@example.com<br/>role=Student<br/>account_status=Pending<br/>email_confirmed=false"]
    S["Student id=s_1<br/>user_id=u_1 (unique)"]
    O["OtpCode id=o_1<br/>email=user@example.com<br/>code_hash=SHA-256(...)<br/>purpose=Registration<br/>attempt_count=0<br/>expires_at=+10min"]
  end
  U -->|"provisions"| S
  U -->|"has"| O
```

## 2. Published quiz with in-progress attempt and shuffled answers

```mermaid
flowchart LR
  subgraph AppDBcontext
    Q["Quiz id=q_77<br/>title='Math 101'<br/>status=Published<br/>duration_minutes=30<br/>pass_score=70<br/>max_attempts=3"]
    A1["Question id=qa_1<br/>points=10"]
    O1["Option id=oa_1<br/>content='A'<br/>is_correct=true"]
    O2["Option id=oa_2<br/>content='B'<br/>is_correct=false"]
    AT["QuizAttempt id=at_1<br/>student_id=st_9<br/>status=InProgress<br/>start_time=T0<br/>deadline=T0+30min"]
    ANS1["AttemptAnswer id=an_1<br/>attempt_id=at_1<br/>question_id=qa_1<br/>selected_option_id=oa_2<br/>order_index=1 (persisted shuffle)"]
    ANS2["AttemptAnswer id=an_2<br/>attempt_id=at_1<br/>question_id=qa_2<br/>selected_option_id=(null)<br/>order_index=2"]
  end
  Q -->|"has"| A1
  A1 -->|"has"| O1
  A1 -->|"has"| O2
  Q -->|"attempted_by"| AT
  AT -->|"answers"| ANS1
  AT -->|"answers"| ANS2
```

## 3. Refresh-token family with reuse detected

```mermaid
flowchart LR
  subgraph AppDBcontext
    U["ApplicationUser id=u_1"]
    RT1["RefreshToken id=rt_1<br/>family_id=f_1<br/>token_hash=SHA-256(...)<br/>revoked_at=null<br/>expires_at=+7d"]
    RT2["RefreshToken id=rt_2<br/>family_id=f_1<br/>token_hash=SHA-256(...)<br/>revoked_at=T1 (rotated)<br/>replaced_by_token_id=rt_3"]
    RT3["RefreshToken id=rt_3<br/>family_id=f_1<br/>token_hash=SHA-256(...)<br/>revoked_at=null"]
  end
  U -->|"owns"| RT1
  U -->|"owns"| RT2
  U -->|"owns"| RT3
  RT2 -->|"replaced_by"| RT3
  RT1 -.->|"replay detected → revoke family"| RT3
```

## 4. Admin stats cache snapshot

```mermaid
flowchart LR
  subgraph IMemoryCache
    C1["admin:stats (TTL 5m)<br/>total_users=120<br/>active_users_today=15<br/>total_quizzes=8<br/>total_attempts=340<br/>avg_pass_rate=0.72"]
  end
  subgraph AppDBcontext
    U2["ApplicationUser (count)"]
    Q2["Quiz (count)"]
    AT2["QuizAttempt (count, passed)"]
  end
  C1 -.->|"computed from"| U2
  C1 -.->|"computed from"| Q2
  C1 -.->|"computed from"| AT2
```