# StockFlow API

A RESTful inventory and stock management Web API built with **ASP.NET Core**, **Entity Framework Core**, and **SQLite**.

Designed with a clean layered architecture, the project emphasizes domain isolation, explicit type safety, and predictable error handling via a centralized Result Pattern.

---

## Key Features

* **Inventory & Category Management:** Complete CRUD workflows with business validation rules (unique SKU enforcement and cascade-delete prevention).
* **Aggregated Stock Reporting:** Category-level analytics (variety count, total quantities, and stock value) powered by optimized LINQ `GroupBy` projections (`/api/products/report`).
* **Asynchronous Backup & Export:** Thread-safe JSON serialization and local disk export (`products_backup.json`) with defensive I/O exception handling (`/api/products/export`).
* **Service Result Pattern:** Unified response envelope (`ServiceResponse`) carrying operational outcomes and error types mapped cleanly to HTTP status codes (200, 400, 404, 500).
* **Defensive DTO Mapping:** Dedicated Data Transfer Objects preventing circular references and decoupling API contracts from database entities.

---

## Architecture

The codebase follows a clear separation of concerns:

* **Presentation Layer (Controllers):** Thin HTTP endpoints responsible solely for routing, status code translation, and request dispatching.
* **Business Logic Layer (Services):** Domain operations, validation rules, data orchestration, and custom result packaging behind service interfaces.
* **Data Access Layer (Data & Models):** Entity Framework Core `DbContext` managing SQLite persistence, migrations, and relational integrity.
* **Contracts (DTOs & Common):** Strongly typed models for input/output payloads and unified service envelopes.

---

## Tech Stack

* **Runtime & Framework:** ASP.NET Core Web API (.NET)
* **ORM & Database:** Entity Framework Core / SQLite
* **Documentation:** Swagger / OpenAPI UI
