# AGENTS.md - Project Context & Rules

## Tech Stack & Architecture
- Framework: .NET 8/9 ASP.NET Core Web API (Controllers)
- Data Access: Entity Framework Core (InMemory provider for local dev)
- Architecture: Controller -> Service -> Repository -> DbContext
- Never expose EF Core Entities directly in API endpoints; always use DTOs (`CreateEmployeeDto`, `UpdateEmployeeDto`, `EmployeeResponseDto`).

## Domain Model: Employee
- `Code` (string, Required, Unique, e.g., "EMP001")
- `Name` (string, Required, MaxLength 100)
- `Salary` (decimal, Range > 0)
- `Age` (int, Range 18 to 65)

## Coding Standards
- Use primary constructors and async/await (`CancellationToken` passed down to EF Core).
- Return standard `ActionResult<T>` with proper HTTP status codes (200, 201, 204, 400, 404, 409).
- Use global exception handling (`ProblemDetails`).

## Verification Commands
- Build: `dotnet build`
- Test: `dotnet test`
- Always run `dotnet test` after modifying code to ensure zero regressions.