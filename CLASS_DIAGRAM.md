```mermaid
classDiagram
    class User {
        +Guid Id
        +string Email
        +string Username
        +string PasswordHash
        +int Credits
        +DateTime RegisteredAt
        +DateTime LastCreditGrant
    }

    class UserTask {
        +Guid Id
        +Guid UserId
        +TaskStatus Status
        +int? Cost
        +int? Duration
        +DateTime CreatedAt
        +DateTime? ExecutedAt
        +string FailureReason
    }

    class CreditTransaction {
        +Guid Id
        +Guid UserId
        +int Amount
        +TransactionType Type
        +Guid? TaskId
        +DateTime CreatedAt
    }

    class IAuthService {
        +RegisterAsync(RegisterRequest) AuthResponse
        +LoginAsync(LoginRequest) AuthResponse
        +GetUserAsync(Guid) UserInfo
    }

    class ICreditService {
        +GetBalanceAsync(Guid) int
        +GetTransactionsAsync(Guid) List~TransactionResponse~
    }

    class ITaskService {
        +CreateTaskAsync(Guid) TaskResponse
        +GetTaskAsync(Guid, Guid) TaskResponse
        +GetTasksAsync(Guid) List~TaskResponse~
        +ExecuteTaskAsync(Guid, Guid) TaskResponse
        +CompleteTaskAsync(Guid) Task
    }

    class Hangfire {
        +Enqueue()
        +Schedule()
        +RecurringJob
    }

    User "1" -- "0..*" UserTask : creates
    User "1" -- "0..*" CreditTransaction : has
    UserTask "1" -- "0..1" CreditTransaction : associated with
    
    Program ..> Hangfire : configures
    ITaskService ..> Hangfire : uses
    Program ..> IAuthService : depends
    Program ..> ICreditService : depends
    Program ..> ITaskService : depends
```
