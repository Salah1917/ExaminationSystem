# 01 — Use Case Diagrams

Mermaid has no native UML use-case syntax, so actors are plain nodes and use
cases are ellipses in `flowchart` form — visually equivalent, render-safe.

## Guest / Visitor

```mermaid
flowchart LR
  Guest((Guest / Unregistered))
  Student((Registered Student))
  Admin((Administrator))

  Guest --> UC1((Register))
  Guest --> UC2((Login))
  Guest --> UC3((Forgot / Reset Password))
  Guest --> UC4((Verify OTP))
  Student --> UC5((Refresh Token))
  Student --> UC6((Logout))
  Student --> UC7((Browse Published Diplomas / Quizzes))
  Student --> UC8((Start / Resume Quiz Attempt))
  Student --> UC9((View Own Attempt History))
  Admin --> UC10((Create / Edit Quiz))
  Admin --> UC11((Publish / Unpublish Quiz))
  Admin --> UC12((Validate Quiz Before Publish))
  Admin --> UC13((Publish / Unpublish Diploma))
  Admin --> UC14((View Statistics & Analytics))
```

## Admin

```mermaid
flowchart LR
  Admin((Administrator))
  Admin --> UC1((Manage Diplomas: create, publish, unpublish))
  Admin --> UC2((Manage Quizzes: create, add questions/options, publish, unpublish))
  Admin --> UC3((Pre-publish validation: structure, options, correct answer))
  Admin --> UC4((View Stats & Analytics: pass rates, attempts over time, top failed questions))
  Admin --> UC5((Monitor users and account statuses))
```