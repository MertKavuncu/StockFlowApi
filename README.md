# StockFlow API

A RESTful inventory and stock management Web API built with **ASP.NET Core**, **Entity Framework Core**, and **SQLite**.

Designed with a clean layered architecture, the project emphasizes domain isolation, stateless JWT security, role-based access control, and predictable error handling via a centralized Result Pattern.

## Key Features

- **Authentication & Authorization:** Stateless JWT authentication (`HMACSHA512`), salted password hashing, and role-based access control (`Viewer`, `WarehouseStaff`, `Admin`).
- **Inventory & Category Management:** Complete CRUD workflows with unique SKU enforcement, name-based product filtering, and cascade-delete prevention.
- **Aggregated Stock Reporting:** Category-level analytics (variety count, total quantities, and stock value) powered by LINQ `GroupBy` projections (`/api/products/report`).
- **Asynchronous Backup & Export:** JSON serialization and local disk export (`products_backup.json`) with defensive I/O exception handling (`/api/products/export`).
- **Validation & Middlewares:** Input validation via `FluentValidation`, centralized global exception handling, and structured HTTP request/response logging.
- **Service Result Pattern:** Unified response envelope (`ServiceResponse`) mapping operational outcomes and error types cleanly to HTTP status codes.
- **Unit Testing:** 31 passing `xUnit` tests covering business rules, validation scenarios, and authorization guards using `Moq` and EF Core `InMemory`.

## Architecture

The codebase follows a clear separation of concerns:

- **Presentation Layer (Controllers):** Thin HTTP endpoints responsible for routing, authorization policies, and status code translation.
- **Business Logic Layer (Services):** Domain operations, authentication workflows, validation orchestration, and result packaging behind service interfaces.
- **Validation & Pipeline (Validators & Middlewares):** Isolated DTO validation rules, global exception catching, and request/response logging.
- **Data Access Layer (Data & Models):** Entity Framework Core `DbContext` managing SQLite persistence, migrations, and relational integrity.
- **Contracts (DTOs & Common):** Dedicated Data Transfer Objects, domain enums, and unified service envelopes.

## Tech Stack

- **Runtime & Framework:** ASP.NET Core Web API (.NET)
- **ORM & Database:** Entity Framework Core / SQLite
- **Security & Validation:** JWT Bearer Authentication, FluentValidation
- **Testing:** xUnit, Moq, EF Core InMemory
- **Documentation:** Swagger / OpenAPI UI
