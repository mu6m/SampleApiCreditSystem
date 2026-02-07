# 🗄️ Database Relationships

This diagram illustrates the Entity-Relationship (ER) model for the Credit Management API database (`credits.db`).

```mermaid
erDiagram
    User ||--o{ UserTask : "creates (1:N)"
    User ||--o{ CreditTransaction : "has (1:N)"
    UserTask ||--o| CreditTransaction : "pays for (1:0..1)"

    User {
        Guid Id PK
        string Email
        string Username
        string PasswordHash
        int Credits "Default: 500"
        datetime RegisteredAt
        datetime LastCreditGrant
    }

    UserTask {
        Guid Id PK
        Guid UserId FK
        string Status "Created, Running, Completed, Failed, Rejected"
        int Cost "Random 1-150"
        int Duration "Random 10-40s"
        datetime CreatedAt
        datetime ExecutedAt
        string FailureReason
    }

    CreditTransaction {
        Guid Id PK
        Guid UserId FK
        int Amount "+/- value"
        string Type "Initial, AutoGrant, TaskExecution"
        Guid TaskId FK "Nullable"
        datetime CreatedAt
    }
```