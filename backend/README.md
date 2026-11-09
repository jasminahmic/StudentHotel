# Student Hotel – backend

.NET 8 Web API. See the [main README](../README.md) for the whole project and how to start it.

## Projects

| Project | Contents |
| --- | --- |
| StudentHotel.Domain | Entities and enums (Accommodation, Finance, Identity, Jobs, Settings) |
| StudentHotel.Application | CQRS commands and queries (MediatR) in `Modules/`, validators, DTOs, abstractions |
| StudentHotel.Infrastructure | EF Core (DatabaseContext, Fluent API configurations, migrations, seeders), JWT, e-mail, Stripe, job scheduler |
| StudentHotel.API | Controllers, middleware, Program.cs (startup project) |
| StudentHotel.Shared | Shared constants, DTOs and options classes |
| StudentHotel.Tests | xUnit unit tests (handlers, validators) and integration tests (login/refresh, role policies) |

## Common commands

```bash
dotnet run --project StudentHotel.API --launch-profile https   # https://localhost:7260
dotnet test

# New migration (migrations live in Infrastructure)
dotnet ef migrations add <Name> -p StudentHotel.Infrastructure -s StudentHotel.API
```

A running API locks the DLLs in `bin/`: stop it before `dotnet build` or `dotnet test`.
After changing a query or command, restart the API (hot reload does not apply it).
