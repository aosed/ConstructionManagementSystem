# Construction Management System

A C# console application (Arabic UI) for managing construction projects: projects and budgets, tasks, employees, resources and their usage, and income/expense transactions, with a per-project financial report. It is a layered OOP exercise built around Entity Framework Core models — `Models` for the domain, `Services` for the interactive operations, and `Data` for the EF Core context.

## What it does

The main menu (Arabic, UTF-8 console) offers 13 operations:

1. Add a project, and update a project's budget
2. Add a task, and update a task's status
3. Assign an employee to a project
4. Add a resource, and record resource usage against a task
5. Add a financial transaction (income or expense)
6. List all projects, tasks, employees, and resources
7. Show a project's financial report

On startup it seeds demo data (one project, one employee, sample tasks) so the menus have something to show.

## Domain model

| Entity | Key fields | Relationships |
|---|---|---|
| `ConstructionProject` | Name, Budget, StartDate, EndDate, Status | Has many tasks, employees, transactions |
| `ProjectTask` | Name, Description, dates, Status | Belongs to a project; optional employee; has resource usages |
| `Employee` | FirstName, LastName, Role | Optional project; has tasks |
| `Resource` | Name, Quantity, UnitCost, Unit | Has usages |
| `ResourceUsage` | QuantityUsed, UsageDate | Links a resource to a task |
| `PaymentTransaction` | Type (income/expense), Amount, Date, Description | Belongs to a project |

Relationships are configured explicitly in `Data/ConstructionDbContext.cs` (`MyDatabase`) with EF Core fluent API.

## Stack

- C# · .NET 9 (console executable)
- Entity Framework Core 9.0.8 (Sqlite provider packages referenced)

## Run locally

Requires the .NET 9 SDK:

```bash
dotnet run
```

## Project structure

```
Program.cs                          Console entry point and Arabic main menu
Models/                             Domain entities (project, task, employee, resource, ...)
Services/ProjectService.cs          ProjectManager: all interactive operations
Data/ConstructionDbContext.cs       EF Core DbContext (MyDatabase) and relationships
ConstructionManagementSystem.csproj .NET 9 project file
```

## Known limitations

- **Database provider is not wired up yet:** `MyDatabase.OnConfiguring` does not call `UseSqlite(...)` (or any provider), so as committed the EF Core context has no provider configured and `EnsureCreated()` cannot create a database. Adding the provider configuration is the first fix needed before the persistence layer can run end to end.
- Demo seed data is inserted on every startup, so repeated runs accumulate duplicate sample records once persistence works.
- Console UI only — no web/API layer, no authentication, and no automated tests.

## License

Apache License 2.0 — see [LICENSE](LICENSE).
