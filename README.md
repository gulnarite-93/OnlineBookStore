# OnlineBookStore

[![CI](https://github.com/gulnarite-93/OnlineBookStore/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/gulnarite-93/OnlineBookStore/actions/workflows/ci.yml)

A layered .NET 10 Web API and ASP.NET Core MVC bookstore application featuring catalog search, JWT authentication, transactional checkout, simulated payments, and automated CI testing.

## About

**OnlineBookStore** is a **portfolio project** built to demonstrate clean N-tier architecture, transactional order processing, optimistic concurrency control, and decoupled web consumption in .NET 10. There are no real customers, inventory, or commercial sales, and all payment processing is strictly **simulated** using an in-process fake gateway.

## Features

- **Book Catalog Management**: CRUD for books, authors, and categories with Entity Framework Core Fluent API configurations and seed data.
- **Search, Filtering, Sorting & Pagination**: Server-side `IQueryable` filtering (case-insensitive search across title, author, and ISBN; category, author, price range, in-stock filter), sorting (`title`, `price`, `year`, `newest`), and bounded pagination (`AsNoTracking` reads).
- **Authentication & Role-Based Authorization**: ASP.NET Core Identity + JWT Bearer tokens with `Admin` and `Customer` roles.
- **Shopping Cart & Transactional Checkout**: Per-user persistent cart, stock validation, atomic order creation inside a database transaction, stock deduction, and `RowVersion` optimistic concurrency protection.
- **Order Lifecycle & Status Transitions**: Forward-only status flow (`Pending -> Paid -> Shipped -> Delivered`), order cancellation (`Pending` for customers, `Pending`/`Paid` for admins) with automatic stock restoration.
- **Simulated Payment Gateway**: Luhn card validation, masked card storage (`CardLast4` only), unique `TXN-` references, and multi-attempt payment history per order.
- **Validation & Global Error Handling**: Automatic FluentValidation pipeline and unified `ProblemDetails` / `ValidationProblemDetails` responses via `IExceptionHandler`.
- **Azerbaijani MVC Storefront (`OnlineBookStore.Web`)**: Responsive Bootstrap UI with catalog browsing, cookie-backed authentication, cart management, checkout, simulated card payment, and order history.

## Tech Stack

- **Runtime & Frameworks**: C#, .NET 10, ASP.NET Core Web API, ASP.NET Core MVC
- **Data Access**: Entity Framework Core, SQL Server, SQLite (in-memory for unit tests)
- **Security & Validation**: ASP.NET Core Identity, JWT Bearer Authentication, Cookie Authentication, FluentValidation
- **Testing & CI**: xUnit, Moq, FluentAssertions, GitHub Actions

## Architecture

The solution follows a strict layered dependency model for the backend while keeping the MVC web frontend completely decoupled over HTTP:

- **OnlineBookStore.Domain** — Entities (`Book`, `Author`, `Category`, `ApplicationUser`, `Cart`, `CartItem`, `Order`, `OrderItem`, `Payment`), enums (`OrderStatus`, `PaymentStatus`), and role constants.
- **OnlineBookStore.Data** — `AppDbContext` (`IdentityDbContext`), Fluent API configurations, repositories, EF Core migrations, and database seeders.
- **OnlineBookStore.Business** — Service interfaces and implementations, DTOs, manual entity-to-DTO mappings, FluentValidation validators, and `FakePaymentGateway`.
- **OnlineBookStore.Api** — REST controllers, JWT configuration, Swagger/OpenAPI with Bearer support, validation action filter, and global exception handler.
- **OnlineBookStore.Web** — Standalone ASP.NET Core MVC storefront communicating exclusively with `OnlineBookStore.Api` via a typed `HttpClient` (`IApiClient` / `ApiClient`).
- **OnlineBookStore.Tests** — xUnit unit test suite using SQLite in-memory databases and Moq.

```mermaid
flowchart LR
    Web["OnlineBookStore.Web (MVC)"] -->|HTTP / JSON| Api["OnlineBookStore.Api"]
    Api --> Business["OnlineBookStore.Business"]
    Business --> Data["OnlineBookStore.Data"]
    Data --> Domain["OnlineBookStore.Domain"]
    Tests["OnlineBookStore.Tests"] --> Business
    Tests --> Data
    Tests --> Domain
```

## Design Decisions

- **Separate `Api` and `Web` projects**: Decoupling the MVC frontend from `Business` and `Data` proves the API works independently over HTTP/JSON and keeps UI concerns isolated from domain and persistence logic.
- **Dedicated DTOs and manual mapping**: Request/response DTOs prevent over-posting and entity leakage, while manual extension mappings avoid runtime reflection overhead and keep transformations explicit and type-safe.
- **`IPaymentGateway` abstraction**: Isolating card processing behind `IPaymentGateway` allows `FakePaymentGateway` to be swapped for a real payment provider (e.g., Stripe or local acquiring APIs) without modifying `PaymentService`.
- **Snapshotting `BookTitle` and `UnitPrice` on `OrderItem`**: Copying the book title and unit price at checkout preserves accurate historical order receipts even if catalog prices or titles change later.
- **Optimistic concurrency with `RowVersion`**: Adding a SQL Server `rowversion` concurrency token on `Book` prevents overselling when multiple users race to buy the remaining stock at the same time.
- **Never storing sensitive card fields**: Full card numbers, CVV codes, and expiry dates are never saved to the database, `TempData`, `Session`, cookies, or logs—only `CardLast4` and a generated `TransactionReference` are persisted. On failed payment attempts in `Web`, card inputs are cleared before re-rendering and marked `autocomplete="off"`.
- **Storing JWT in an encrypted `HttpOnly` cookie in `Web`**: Keeps the Bearer token inaccessible to client-side JavaScript (XSS mitigation) and out of URLs/logs, while letting `ApiClient` attach `Authorization: Bearer <token>` on server-to-API calls.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (SQL Server Express or LocalDB)

### Setup & Database Migration

1. Clone the repository:
   ```bash
   git clone https://github.com/gulnarite-93/OnlineBookStore.git
   cd OnlineBookStore
   ```

2. Update the connection string in `OnlineBookStore.Api/appsettings.Development.json` to match your SQL Server instance (example for SQL Server Express):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=OnlineBookStoreDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=30"
   }
   ```

3. Apply EF Core migrations to create and initialize the database:
   ```bash
   dotnet ef database update --project OnlineBookStore.Data --startup-project OnlineBookStore.Api
   ```

4. Confirm the API URL in `OnlineBookStore.Web/appsettings.json`:
   ```json
   "ApiSettings": {
     "BaseUrl": "https://localhost:7118"
   }
   ```

### Running Both API and Web Together

#### In Visual Studio (Multiple Startup Projects)
1. Right-click the **OnlineBookStore** solution in **Solution Explorer** and select **Configure Startup Projects...** (or **Properties** → **Common Properties** → **Startup Project**).
2. Choose **Multiple startup projects**.
3. Set the **Action** to **Start** for both **OnlineBookStore.Api** and **OnlineBookStore.Web** (and move `OnlineBookStore.Api` above `OnlineBookStore.Web`).
4. Click **OK** and press **F5** (or **Ctrl+F5**) to launch both projects together.

#### Using .NET CLI (two terminals)
```bash
# Terminal 1 (API)
dotnet run --project OnlineBookStore.Api --launch-profile https

# Terminal 2 (Web)
dotnet run --project OnlineBookStore.Web --launch-profile https
```

> **Note:** On the first startup, connecting to SQL Server and seeding initial roles, users, and catalog records may take **20–30 seconds**.

- **API Swagger UI**: `https://localhost:7118/swagger` (HTTP fallback: `http://localhost:5297/swagger`)
- **Web Storefront**: `https://localhost:7068` (HTTP fallback: `http://localhost:5276`)
- **Development Admin Account** (loaded from `AdminSeed` in `OnlineBookStore.Api/appsettings.Development.json`, for local development only): `admin@bookstore.az` / `Admin123!`

## Test Cards

Use these simulated test cards on the checkout payment screen:

| Card Number | Outcome | Message / Behavior |
|---|---|---|
| `4242 4242 4242 4242` | Succeeded | Payment succeeds (`Paid`), generates `TXN-...` reference |
| `4000 0000 0000 0002` | Failed | Declined (`"Kart rədd edildi"`), order stays `Pending` |
| `4000 0000 0000 9995` | Failed | Insufficient funds (`"Kartda kifayət qədər vəsait yoxdur"`), order stays `Pending` |

Any other Luhn-valid 13–19 digit card number with a valid future expiry date and a 3–4 digit CVV also succeeds.

## Running Tests

The `OnlineBookStore.Tests` project contains **60 unit tests** covering services (`AuthService`, `BookService`, `CartService`, `OrderService`), payments (`FakePaymentGateway`, `PaymentService`), and FluentValidation validators. Tests run against isolated SQLite in-memory databases (no SQL Server instance is required):

```bash
dotnet test
```

GitHub Actions automatically runs `dotnet restore`, `dotnet build --no-restore -c Release`, and `dotnet test --no-build -c Release` on every push and pull request targeting `master`.

## API Overview

| Group | Endpoints | Auth Requirement |
|---|---|---|
| **Auth** | `POST /api/auth/register`, `POST /api/auth/login` | Public (`AllowAnonymous`) |
| **Books** | `GET /api/books`, `GET /api/books/{id}` | Public (`AllowAnonymous`) |
| **Books (Admin)** | `POST /api/books`, `PUT /api/books/{id}`, `DELETE /api/books/{id}` | `Admin` role |
| **Authors** | `GET /api/authors`, `GET /api/authors/{id}` | Public (`AllowAnonymous`) |
| **Authors (Admin)** | `POST /api/authors`, `PUT /api/authors/{id}`, `DELETE /api/authors/{id}` | `Admin` role |
| **Categories** | `GET /api/categories`, `GET /api/categories/{id}` | Public (`AllowAnonymous`) |
| **Categories (Admin)** | `POST /api/categories`, `PUT /api/categories/{id}`, `DELETE /api/categories/{id}` | `Admin` role |
| **Cart** | `GET /api/cart`, `POST /api/cart/items`, `PUT /api/cart/items/{bookId}`, `DELETE /api/cart/items/{bookId}`, `DELETE /api/cart` | Authenticated (`Customer` / `Admin`) |
| **Orders** | `POST /api/orders`, `GET /api/orders`, `GET /api/orders/{id}`, `POST /api/orders/{id}/cancel` | Authenticated (`Customer` / `Admin`) |
| **Orders (Admin)** | `GET /api/orders/all`, `PUT /api/orders/{id}/status` | `Admin` role |
| **Payments** | `POST /api/orders/{id}/pay`, `GET /api/orders/{id}/payments` | Authenticated (`Order owner`; `GET` also allows `Admin`) |

## Security Notes

- The `Jwt:SecretKey` and `AdminSeed:Password` values in `OnlineBookStore.Api/appsettings.Development.json` are **strictly for local development**.
- `OnlineBookStore.Api/appsettings.json` intentionally leaves `Jwt` and `AdminSeed` secrets empty.
- In production or staging environments, supply secrets via `dotnet user-secrets`, environment variables, or a dedicated secret manager rather than committing credentials to source control.

## Known Limitations / Future Work

- **True parallel `RowVersion` concurrency test**: SQLite in-memory does not natively auto-generate SQL Server `rowversion` tokens, so real concurrent checkout contention on the same `Book` row is not simulated in the automated SQLite test suite.
- **Book cover images**: Seeded books do not host image files locally; the MVC storefront renders clean placeholders when `CoverImageUrl` is absent.
- **Admin panel in MVC**: Admin catalog and order management (`POST/PUT/DELETE` books, authors, categories, and updating order statuses) are currently exposed via `OnlineBookStore.Api` / Swagger rather than an Admin UI in `OnlineBookStore.Web`.
- **Future enhancements**: Refresh tokens, email confirmation & password reset flows, Docker Compose setup, and Redis caching for catalog queries.
