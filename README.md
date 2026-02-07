# Credit Management API

A .NET 8 Web API for managing user credits and tasks.

## 🚀 How to Run

1. **Prerequisites**: .NET 8 SDK
2. **Start the API**:
   ```bash
   dotnet watch run
   ```
   The API will start at `http://localhost:5268`.
   - **Swagger UI**: `/swagger`
   - **Hangfire Dashboard**: `/hangfire`
3. **Run Tests** (Optional):
   ```bash
   ./test_api.sh
   ```
   *Note: Ensure the API is running in a separate terminal before running the test script.*

## 📚 Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | ❌ |
| POST | `/api/auth/login` | Login (returns JWT) | ❌ |
| GET | `/api/me` | Get current user info | ✅ |
| GET | `/api/me/credits` | Get current credit balance | ✅ |
| GET | `/api/me/transactions` | Get transaction history | ✅ |
| POST | `/api/tasks` | Create a new task (Free) | ✅ |
| GET | `/api/tasks` | List all user tasks | ✅ |
| GET | `/api/tasks/{id}` | Get specific task details | ✅ |
| POST | `/api/tasks/{id}/execute` | Execute task (Costs 1-150 credits) | ✅ |

## 📐 Business Rules

### Authentication
- **Username**: Lowercase letters and numbers only.
- **Password**: Min 8 chars, mixed letters & numbers.

### Credits
- **Initial**: 500 credits.
- **Auto-Grant**: 100 credits every 3 days.
- **Task Cost**: Random 1-150.
- **Task Duration**: Random 10-40s.


## 🏗 Design Decisions & Trade-offs

### 1. Persistent Execution (Hangfire)
- **Decision**: Used `Hangfire` for background task execution and scheduling.
- **Why**: Guarantees task completion even if the server crashes during execution (Reliability).
- **Implementation**: `ExecuteTaskAsync` schedules a job (`CompleteTaskAsync`) to run after the duration.

### 2. Credit Transactions
- **Decision**: Credits are deducted *before* execution starts.
- **Why**: Prevents users from executing tasks they cannot afford.

### 3. Scheduler (Hangfire)
- **Decision**: Used Hangfire Deferred Jobs for per-user scheduling.
- **Why**: Precise "Every 3 Days" timing from registration date.
- **Implementation**: 
  - Register: Schedule job +3 days.
  - Job Execution: Grant **100 credits** -> Schedule *next* job +3 days.

### 4. Database
- **Decision**: SQLite.
- **Why**: zero-config, portable, sufficent for this demo scope.

## 📦 Project Structure
- `Controllers/`: API Endpoints
- `Services/`: Business Logic (`TaskService`, `AuthService`, etc.)
- `Models/`: Database Entities (`User`, `UserTask`, `CreditTransaction`)
- `DTOs/`: Data Transfer Objects (API Request/Response shapes)
- `Jobs/`: Background Jobs (Quartz)
- `Data/`: EF Core Context


## TRADEOFFS
-  should we give the client 10 or 100 credits every 3 days?
-  email verification?
-  can you refund the credits in any way?
-  Hangfire Best solution?
-  DevExpress Best solution?