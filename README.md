# OnlineBookStore

A layered .NET 10 Web API and ASP.NET Core MVC solution for an online bookstore.

## Solution Structure

- **OnlineBookStore.Domain** — Core domain models, enums, and constants.
- **OnlineBookStore.Data** — Data access layer with Entity Framework Core (`AppDbContext`, Identity, repositories, migrations).
- **OnlineBookStore.Business** — Business logic, services, DTOs, manual mappings, and FluentValidation validators.
- **OnlineBookStore.Api** — ASP.NET Core Web API with Swagger UI, JWT authentication, and global exception handling.
- **OnlineBookStore.Web** — ASP.NET Core MVC web storefront consuming `OnlineBookStore.Api` via typed `HttpClient`.
- **OnlineBookStore.Tests** — xUnit test project.

## Project Dependencies

- `OnlineBookStore.Api` → `OnlineBookStore.Business` → `OnlineBookStore.Data` → `OnlineBookStore.Domain`
- `OnlineBookStore.Web` is standalone (communicates with `OnlineBookStore.Api` over HTTP only).

## Running Both API and Web Together

### In Visual Studio (Multiple Startup Projects)
1. Right-click the **OnlineBookStore** solution in **Solution Explorer** and select **Configure Startup Projects...** (or **Properties** → **Common Properties** → **Startup Project**).
2. Choose **Multiple startup projects**.
3. Set the **Action** to **Start** for both **OnlineBookStore.Api** and **OnlineBookStore.Web** (and move `OnlineBookStore.Api` above `OnlineBookStore.Web`).
4. Click **OK** and press **F5** (or **Ctrl+F5**) to launch both projects together.

### Using .NET CLI (two terminals)
```bash
# Terminal 1 (API)
dotnet run --project OnlineBookStore.Api --launch-profile https

# Terminal 2 (Web)
dotnet run --project OnlineBookStore.Web --launch-profile https
```

- API Swagger UI: `/swagger` (`http://localhost:5297/swagger` or `https://localhost:7118/swagger`)
- Web UI: `http://localhost:5276` or `https://localhost:7068`
