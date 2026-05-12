## Examination System team 7 - Digital Assessment Platform

A comprehensive digital learning and assessment platform designed to manage structured educational programs (Diplomas) and secure, timed assessments (Quizzes).

### 🚀 Key Features

* **Content Hierarchy:** Organizes learning into **Diplomas** containing multiple **Quizzes**, each consisting of randomized multiple-choice questions.
* **Secure Quiz Engine:**
* **Server-Side Timing:** Prevents client-side manipulation of quiz duration.
* **Anti-Cheating:** Questions and answer options are uniquely shuffled for every student attempt.
* **Auto-Submission:** Automatically submits attempts when the deadline is reached.


* **User Roles & Permissions:**
* **Admin:** Full control over content lifecycle (Draft/Publish), user monitoring, and advanced performance analytics.
* **Student:** Browse published programs, take quizzes, and track personal progress via a dedicated dashboard.


* **Security & Reliability:**
* **Authentication:** Identity management using JWT (Access/Refresh tokens) and OTP email verification.
* **Data Integrity:** Implements **Soft Delete** for all primary entities and **Rate Limiting** to prevent brute-force attacks.
* **Content Guardrails:** Strict validation prevents publishing quizzes without correct answers or required metadata.



### 🛠 Technical Highlights

* **Role-Based Access Control (RBAC):** Enforced via JWT claims to ensure strict separation between Student and Admin actions.
* **Real-time Progress:** Answers are saved instantly to the server to allow resuming attempts in case of connection loss.
* **Analytics Dashboard:** Provides insights into pass rates, average scores, and "Top Failed Questions" to help improve assessment quality.

### 🔄 Content Lifecycle

1. **Draft:** Content is being built and is invisible to students.
2. **Ready:** Pre-publish checklist ensures the quiz is valid (has questions, correct answers, etc.).
3. **Published:** Content becomes live and accessible to enrolled students.
