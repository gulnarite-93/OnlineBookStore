# OnlineBookStore

A layered .NET 10 Web API solution for an online bookstore.

## Solution Structure

- **OnlineBookStore.Domain** — Core domain models and abstractions.
- **OnlineBookStore.Data** — Data access layer with Entity Framework Core (`AppDbContext`) and SQL Server configuration.
- **OnlineBookStore.Business** — Business logic and service layer.
- **OnlineBookStore.Api** — ASP.NET Core Web API with Swagger UI and dependency injection setup.
- **OnlineBookStore.Tests** — xUnit test project.

## Project Dependencies

`OnlineBookStore.Api` → `OnlineBookStore.Business` → `OnlineBookStore.Data` → `OnlineBookStore.Domain`

## Getting Started

```bash
dotnet restore
dotnet build
dotnet run --project OnlineBookStore.Api
```

When running in the `Development` environment, Swagger UI is available at `/swagger`.
