# TaskFlow API

A production-ready REST API built with **.NET 10**, Clean Architecture, CQRS, MediatR, EF Core 10, JWT auth, and OpenAPI 3.1.

## Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10 LTS + C# 14 |
| Architecture | Clean Architecture + CQRS |
| Mediator | MediatR 12 |
| ORM | EF Core 10 (SQL Server) |
| Auth | JWT Bearer (ASP.NET Core) |
| Validation | FluentValidation 11 |
| Docs | OpenAPI 3.1 + Scalar UI |
| Tests | xUnit + FluentAssertions + NSubstitute |
| Container | Docker + Docker Compose |

## Project Structure

```
TaskFlow/
├── src/
│   ├── TaskFlow.Domain/          # Entities, Enums, Exceptions (no dependencies)
│   ├── TaskFlow.Application/     # CQRS handlers, interfaces, validators, behaviors
│   ├── TaskFlow.Infrastructure/  # EF Core, JWT, BCrypt, repositories
│   └── TaskFlow.API/             # Minimal API endpoints, middleware, OpenAPI
└── tests/
    └── TaskFlow.UnitTests/       # xUnit unit tests
```

## Getting Started

### Option A — Docker Compose (recommended)

```bash
git clone https://github.com/YOUR_USERNAME/taskflow-api
cd taskflow-api
docker-compose up --build
```

API runs at `http://localhost:5000`  
Scalar docs at `http://localhost:5000/scalar/v1`

### Option B — Local (requires SQL Server)

1. Update `appsettings.Development.json` connection string
2. Run migrations:
```bash
cd src/TaskFlow.API
dotnet ef database update --project ../TaskFlow.Infrastructure
```
3. Start the API:
```bash
dotnet run
```

## API Endpoints

### Auth
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and receive JWT |

### Tasks (requires JWT)
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Get all your tasks |
| GET | `/api/tasks/{id}` | Get task by ID |
| POST | `/api/tasks` | Create a task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Architecture Highlights

### CQRS with MediatR
Every operation is a `Command` or `Query`. Handlers are isolated and testable.

### Pipeline Behaviors
- **ValidationBehavior** — runs FluentValidation before any handler
- **LoggingBehavior** — logs request timing; warns on slow handlers (>500ms)

### Domain Model
`TaskItem` and `AppUser` are rich domain entities — all mutations go through methods, not property setters. Factory method `TaskItem.Create(...)` enforces invariants.

### Result Pattern
All handlers return `Result<T>` — no exceptions for expected failures like "not found" or "already exists".

### C# 14 Features Used
- `field` keyword for backing field access in properties
- Primary constructors throughout
- Collection expressions `[]`
- `ArgumentException.ThrowIfNullOrWhiteSpace`

## Running Tests

```bash
dotnet test
```

## Adding a Migration

```bash
dotnet ef migrations add <MigrationName> \
  --project src/TaskFlow.Infrastructure \
  --startup-project src/TaskFlow.API
```

## Environment Variables

| Key | Description |
|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Jwt__Secret` | JWT signing secret (min 32 chars) |
| `Jwt__Issuer` | Token issuer |
| `Jwt__Audience` | Token audience |
