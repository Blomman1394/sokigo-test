# AGENTS.md - Backend Technical Reference

Technical specifications and patterns for the C# backend codebase.

## Architecture Patterns

### CQRS Pattern

- **Commands:** Modify state, located in `Application/{Domain}/Commands/`
- **Queries:** Read state, located in `Application/{Domain}/Queries/`
- **Dto:** Incoming data transfer objects, located in `Application/{Domain}/Dto/`
- **Models:** Return models for commands and queries, located in `Application/{Domain}/Models/`
- **Handlers:** Implement `IRequestHandler<TRequest, TResponse>` from MediatR
- **Registration:** Handlers auto-registered via MediatR scanning

### File and Naming Conventions

- **One class per file** — commands, queries, and handlers are always in separate files
- **Command file:** `{Action}{Entity}Command.cs` — contains only the `record` definition
- **Handler file:** `{Action}{Entity}CommandHandler.cs` — contains only the handler class
- **Handler class name:** matches the file name, e.g. `CreateNoteCommandHandler`
- **Never combine** a command/query record and its handler in the same file

### API Controllers

- **Base Class:** `MediatRController` (provides `Mediator` property — defined in `Shared/Controllers/`)
- **Location:** `WebApi/Controllers/`
- **Pattern:** Controllers delegate to MediatR handlers via `Mediator.Send()`
- **Authorization:** Use `[Authorize(Policy = Permissions.{PolicyName})]` attributes
- **Permissions constants:** Defined in `Shared/Permissions.cs`

### Command Handlers

- **Interface:** `IRequestHandler<TCommand, TResponse>`
- **Dependencies:** Repository interfaces, `IUnitOfWork`, `ILogger`
- **Transaction Management:**
  ```csharp
  m_UnitOfWork.BeginTransaction();
  // ... operations ...
  m_UnitOfWork.SaveAndCommit(); // or m_UnitOfWork.Rollback() on error
  ```
- **Error Handling:** Throw domain exceptions (`CreateObjectException`, `UpdateFailureException`, etc.) based on `AppException`

### Query Handlers

- **Interface:** `IRequestHandler<TQuery, TResponse>`
- **Pattern:** Read-only operations, no transactions
- **Dependencies:** Repository interfaces, `ILogger`

### Repositories

- **Interfaces:** `Domain/Infrastructure/`
- **Pattern:** Unit of Work with `IUnitOfWork` for transactions
- **Methods:** Follow async pattern with `CancellationToken`
- **Filtering:** Use `Expression<Func<TEntity, bool>>` for dynamic queries

### IUnitOfWork

Defined in `Shared/IUnitOfWork.cs`:

```csharp
public interface IUnitOfWork
{
    void BeginTransaction();
    void SaveAndCommit();
    void Rollback();
}
```

### Domain Exceptions

Defined in `Shared/AppExceptions.cs`:

```csharp
public class AppException : Exception { ... }
public class CreateObjectException : AppException { ... }
public class UpdateFailureException : AppException { ... }
public class DeleteFailureException : AppException { ... }
public class NotFoundException : AppException { ... }
```

---

## Technical Conventions

### Dependency Injection

- **Constructor Injection:** All dependencies injected via constructor
- **Registration:** Services registered in `Program.cs`
- **Scoped Services:** Repositories, UnitOfWork are scoped per request
- **Singleton Services:** Background services, caches

### Error Handling

- **Domain Exceptions:** Located in `Shared/AppExceptions.cs`
- **Types:** `CreateObjectException`, `UpdateFailureException`, `DeleteFailureException`, `NotFoundException` based on `AppException`
- **Logging:** Use `ILogger` with structured logging (Serilog)
- **Pattern:** Log error, rollback transaction, throw domain exception

### Unit of Work Pattern

```csharp
m_UnitOfWork.BeginTransaction();

try
{
    await repository.AddEntityAsync(entity, cancellationToken);
    m_UnitOfWork.SaveAndCommit();
}
catch (Exception ex)
{
    m_UnitOfWork.Rollback();
    m_Logger.LogError(ex, "Failed to create {EntityType}", nameof(MyEntity));
    throw new CreateObjectException("Failed to create entity", ex);
}
```

### Repository Pattern

```csharp
// Get with filter
var entities = await repository.GetAllAsync(
    e => e.Status == "active",
    cancellationToken);

// Get by ID
var entity = await repository.GetByIdAsync(id, cancellationToken);

// Add
var added = await repository.AddAsync(entity, cancellationToken);

// Remove
await repository.RemoveAsync(id, cancellationToken);
```

### MediatR Handler Pattern

```csharp
public class CommandHandler : IRequestHandler<Command, Response>
{
    readonly IRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;
    readonly ILogger<CommandHandler> m_Logger;

    public CommandHandler(
        IRepository repository,
        IUnitOfWork unitOfWork,
        ILogger<CommandHandler> logger)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
        m_Logger = logger;
    }

    public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        m_Logger.LogInformation("Creating {EntityType}", nameof(Entity));

        m_UnitOfWork.BeginTransaction();

        try
        {
            var entity = new Entity { /* ... */ };
            var added = await m_Repository.AddAsync(entity, cancellationToken);
            m_UnitOfWork.SaveAndCommit();

            m_Logger.LogInformation("Created {EntityType} with id {Id}", nameof(Entity), added.Id);
            return new Response(added.Id, added.Name);
        }
        catch (Exception ex)
        {
            m_UnitOfWork.Rollback();
            m_Logger.LogError(ex, "Failed to create {EntityType}", nameof(Entity));
            throw new CreateObjectException("Failed to create entity", ex);
        }
    }
}
```

---

## Authorization

Authorization uses ASP.NET Core policy-based authorization. Policy name constants are defined in `Shared/Permissions.cs`:

```csharp
public static class Permissions
{
    public const string Administrator = "Administrator";
    public const string Viewer = "Viewer";
    public const string Planner = "Planner";
    public const string Reporter = "Reporter";
}
```

Use on controller actions:

```csharp
[Authorize(Policy = Permissions.Planner)]
[HttpPost]
public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto, CancellationToken ct)
{
    var result = await Mediator.Send(new CreateNoteCommand(dto), ct);
    return Ok(result);
}
```

**Never use:**
```csharp
// ❌ BAD — hardcoded role string
[Authorize(Roles = "Planner")]

// ✅ GOOD — policy constant
[Authorize(Policy = Permissions.Planner)]
```

---

## Domain Structure

### Application Layer

- **Commands:** `Application/{Domain}/Commands/`
- **Queries:** `Application/{Domain}/Queries/`
- **Models:** `Application/{Domain}/Models/`
- **DTOs:** `Application/{Domain}/Dto/`

### Domain Layer

- **Entities:** `Domain/Entities/`
- **Interfaces:** `Domain/Infrastructure/`

### Web API Layer

- **Controllers:** `WebApi/Controllers/`
- **Base classes and helpers:** `Shared/`

---

## Key Dependencies

- **MediatR** — CQRS pattern implementation
- **Entity Framework Core** — ORM (InMemory provider used in this project)
- **Serilog** — structured logging
- **Swashbuckle** — OpenAPI/Swagger

All packages are standard NuGet packages. See `RecruitmentTest.csproj` for versions.

---

## AI Agent Guidelines

1. **CQRS:** Commands modify state, Queries read state — never mix
2. **Transactions:** Always `BeginTransaction()` / `SaveAndCommit()` / `Rollback()` in command handlers
3. **Exceptions:** Always throw domain exceptions (`CreateObjectException` etc.) — never plain `Exception`
4. **Logging:** Use `ILogger` with structured parameters — always log before and after operations
5. **Async:** Full async/await throughout — never `.Result` or `.Wait()`
6. **CancellationToken:** Pass to every async call
7. **Authorization:** Always use `[Authorize(Policy = Permissions.X)]` — never hardcoded role strings
8. **Controllers:** Thin — delegate via `Mediator.Send()`, no business logic
