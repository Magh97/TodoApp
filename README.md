# TodoApp - .NET 10 REST API

A production-ready Todo application built with .NET 10, implementing clean architecture principles with comprehensive authentication, authorization, and full test coverage.

## 🚀 Features

- ✅ **JWT Authentication** - Secure token-based authentication with Bearer tokens
- ✅ **User Management** - Registration and login with password hashing
- ✅ **Todo CRUD Operations** - Create, read, update, and delete todos
- ✅ **User Isolation** - Each user can only access their own todos
- ✅ **Swagger Documentation** - Interactive API documentation with JWT support
- ✅ **PostgreSQL Database** - Production-ready database with Entity Framework Core
- ✅ **Docker Support** - Containerized application with Docker Compose
- ✅ **Comprehensive Testing** - Unit tests, integration tests, and repository tests

## 🛠️ Tech Stack

### Backend
- **Framework**: .NET 10.0
- **Architecture**: Clean Architecture (Domain, Application, Infrastructure, API)
- **API Style**: Minimal APIs
- **Database**: PostgreSQL 16
- **ORM**: Entity Framework Core 10.0.3 with Npgsql provider
- **Authentication**: JWT Bearer tokens with HS256 signing

### Libraries & Packages
- `Microsoft.AspNetCore.Authentication.JwtBearer` - JWT authentication
- `Microsoft.EntityFrameworkCore` - ORM
- `Npgsql.EntityFrameworkCore.PostgreSQL` - PostgreSQL provider
- `Swashbuckle.AspNetCore` - OpenAPI/Swagger documentation
- `xUnit` - Testing framework
- `Microsoft.AspNetCore.Mvc.Testing` - Integration testing

### Testing
- **Unit Tests**: 16 tests (Application layer services)
- **Repository Tests**: 10 tests (Infrastructure layer)
- **Integration Tests**: 14 tests (End-to-end API testing)
- **Total**: 40 tests with 100% pass rate

## 📁 Project Structure

```
TodoApp/
├── TodoApp.Api/                    # API Layer (Minimal APIs)
│   ├── Program.cs                  # Application entry point, DI configuration
│   ├── appsettings.json           # Configuration settings
│   └── Dockerfile                 # Docker image definition
├── TodoApp.Application/            # Application Layer (Business Logic)
│   ├── DTOs/                      # Data Transfer Objects
│   ├── Services/                  # Business services (Auth, Todo, JWT)
│   ├── Repositories/              # Repository interfaces
│   └── Helpers/                   # Utility classes (PasswordHasher)
├── TodoApp.Domain/                 # Domain Layer (Entities)
│   └── Entities/                  # Domain models (User, TodoItem)
├── TodoApp.Infrastructure/         # Infrastructure Layer (Data Access)
│   ├── AppDbContext.cs           # EF Core DbContext
│   └── Repositories/             # Repository implementations
├── TodoApp.Application.Tests/      # Unit tests for Application layer
├── TodoApp.Infrastructure.Tests/   # Unit tests for Infrastructure layer
├── TodoApp.Api.IntegrationTests/   # Integration tests for API
└── docker-compose.yml             # Docker Compose orchestration
```

## 📋 Prerequisites

### Local Development
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL 16](https://www.postgresql.org/download/) (or use Docker)
- IDE: Visual Studio 2022, VS Code, or JetBrains Rider

### Docker Development
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Docker Compose (included with Docker Desktop)

## 🏃 Getting Started

### Option 1: Local Development

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TodoApp
   ```

2. **Configure Database**
   
   Update `TodoApp.Api/appsettings.json` with your PostgreSQL connection:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=todoapp;Username=your_user;Password=your_password"
     }
   }
   ```

3. **Restore packages**
   ```bash
   dotnet restore
   ```

4. **Build the solution**
   ```bash
   dotnet build
   ```

5. **Run database migrations** (if using EF migrations)
   ```bash
   cd TodoApp.Api
   dotnet ef database update
   ```

6. **Run the API**
   ```bash
   dotnet run --project TodoApp.Api
   ```

7. **Access the application**
   - API: `https://localhost:<port>`
   - Swagger UI: `https://localhost:<port>/swagger`

### Option 2: Docker Compose (Recommended)

1. **Start the stack**
   ```bash
   docker compose up --build
   ```

2. **Access the application**
   - API: `http://localhost:8080`
   - Swagger UI: `http://localhost:8080/swagger`
   - PostgreSQL: `localhost:5432`

3. **Stop the stack**
   ```bash
   docker compose down
   ```

4. **Stop and remove volumes** (clears database)
   ```bash
   docker compose down -v
   ```

## 🔐 Authentication

The API uses JWT Bearer token authentication. To access protected endpoints:

1. **Register a new user**
   ```http
   POST /api/auth/register
   Content-Type: application/json

   {
     "userName": "John Doe",
     "email": "john@example.com",
     "password": "SecurePass123!"
   }
   ```

2. **Login to get JWT token**
   ```http
   POST /api/auth/login
   Content-Type: application/json

   {
     "email": "john@example.com",
     "password": "SecurePass123!"
   }
   ```

   Response:
   ```json
   {
     "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
     "expiration": "2026-03-09T12:00:00Z"
   }
   ```

3. **Use the token in requests**
   ```http
   GET /api/todos
   Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```

### Using Swagger UI
1. Click the **"Authorize"** button (lock icon)
2. Enter: `Bearer <your-jwt-token>`
3. Click "Authorize"
4. All subsequent requests will include the token

## 📚 API Endpoints

### Authentication Endpoints

| Method | Endpoint             | Description          | Auth Required |
|--------|---------------------|----------------------|---------------|
| POST   | `/api/auth/register` | Register new user    | ❌            |
| POST   | `/api/auth/login`    | Login user          | ❌            |

### Todo Endpoints

| Method | Endpoint              | Description              | Auth Required |
|--------|-----------------------|--------------------------|---------------|
| GET    | `/api/todos`          | Get all user's todos     | ✅            |
| POST   | `/api/todos`          | Create new todo          | ✅            |
| PUT    | `/api/todos/{id}`     | Update existing todo     | ✅            |
| DELETE | `/api/todos/{id}`     | Delete todo              | ✅            |

### Request/Response Examples

#### Create Todo
```http
POST /api/todos
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Complete project documentation",
  "description": "Write comprehensive README",
  "dueDate": "2026-03-15T18:00:00Z"
}
```

Response (200 OK):
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "title": "Complete project documentation",
  "description": "Write comprehensive README",
  "isCompleted": false,
  "createdAt": "2026-03-09T10:30:00Z",
  "dueDate": "2026-03-15T18:00:00Z"
}
```

#### Update Todo
```http
PUT /api/todos/3fa85f64-5717-4562-b3fc-2c963f66afa6
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Complete project documentation",
  "description": "Write comprehensive README with examples",
  "isCompleted": true,
  "dueDate": "2026-03-15T18:00:00Z"
}
```

## 🧪 Testing

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Project
```bash
# Application layer tests
dotnet test TodoApp.Application.Tests

# Infrastructure layer tests
dotnet test TodoApp.Infrastructure.Tests

# API integration tests
dotnet test TodoApp.Api.IntegrationTests
```

### Test Coverage
- **Application Tests**: 16 tests
  - PasswordHasher (3 tests)
  - AuthService (5 tests)
  - JwtTokenService (2 tests)
  - TodoService (6 tests)

- **Infrastructure Tests**: 10 tests
  - UserRepository (5 tests)
  - TodoItemRepository (5 tests)

- **Integration Tests**: 14 tests
  - 4 happy-path scenarios
  - 10 negative-path scenarios (auth failures, cross-user access, not found, etc.)

## ⚙️ Configuration

### Environment Variables

The application can be configured via `appsettings.json` or environment variables (Docker):

```bash
# Database
ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;Database=todoapp;Username=todoapp;Password=todoapp

# JWT Settings
JwtSettings__SecretKey=YourSuperSecretKeyThatIsAtLeast32CharactersLong!
JwtSettings__Issuer=TodoApp.Api
JwtSettings__Audience=TodoApp.Client
JwtSettings__ExpirationMinutes=120

# ASP.NET Core
ASPNETCORE_ENVIRONMENT=Development
```

### JWT Configuration

Update `appsettings.json`:
```json
{
  "JwtSettings": {
    "SecretKey": "Your-Strong-Secret-Key-At-Least-32-Characters",
    "Issuer": "TodoApp.Api",
    "Audience": "TodoApp.Client",
    "ExpirationMinutes": 120
  }
}
```

**Security Note**: Never commit real secrets to source control. Use environment variables or secret management tools in production.

## 🐳 Docker Configuration

### Build API Image
```bash
docker build -f TodoApp.Api/Dockerfile -t todoapp-api:latest .
```

### Docker Compose Services
- **postgres**: PostgreSQL 16 Alpine (port 5432)
  - Database: `todoapp`
  - User: `todoapp`
  - Password: `todoapp`
  - Volume: `postgres_data` (persistent storage)

- **api**: TodoApp API (port 8080)
  - Auto-restarts on failure
  - Waits for PostgreSQL health check
  - Environment configured via docker-compose.yml

### Manage Docker Environment
```bash
# View logs
docker compose logs -f

# View API logs only
docker compose logs -f api

# Restart services
docker compose restart

# Rebuild and start
docker compose up --build

# Stop without removing volumes
docker compose stop

# Clean everything including volumes
docker compose down -v
```

## 🏗️ Architecture

### Clean Architecture Layers

1. **Domain Layer** (`TodoApp.Domain`)
   - Core business entities
   - No external dependencies
   - Entities: `User`, `TodoItem`

2. **Application Layer** (`TodoApp.Application`)
   - Business logic and orchestration
   - DTOs for data transfer
   - Service interfaces and implementations
   - Repository interfaces

3. **Infrastructure Layer** (`TodoApp.Infrastructure`)
   - Data access implementation
   - Entity Framework Core context
   - Repository implementations
   - External service integrations

4. **API Layer** (`TodoApp.Api`)
   - HTTP endpoints (Minimal APIs)
   - Authentication/Authorization middleware
   - Dependency injection configuration
   - Request/response handling

### Design Patterns
- **Repository Pattern**: Abstracts data access
- **Dependency Injection**: Loose coupling via DI container
- **DTO Pattern**: Separates API contracts from domain models
- **Service Layer Pattern**: Business logic encapsulation

## 🔒 Security Features

- ✅ Password hashing with salt (BCrypt-style)
- ✅ JWT token-based authentication
- ✅ Token expiration (configurable)
- ✅ User isolation (users can only access their own data)
- ✅ Authorization middleware
- ✅ HTTPS redirection
- ✅ Secure token validation (issuer, audience, signature)

## 📈 Future Enhancements

- [ ] Refresh token support
- [ ] Role-based authorization (Admin, User)
- [ ] Todo categories/tags
- [ ] Todo sharing between users
- [ ] Email verification
- [ ] Password reset functionality
- [ ] Rate limiting
- [ ] API versioning
- [ ] Health check endpoints
- [ ] Logging (Serilog integration)
- [ ] CI/CD pipeline
- [ ] Production-ready secrets management

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License.

## 👨‍💻 Author

Developed as a demonstration of .NET 10 clean architecture with comprehensive testing and Docker support.

