🍕 AltioraPizza - High Performance Backend
AltioraPizza is a mission-critical pizza ordering system built with .NET 8 and Clean Architecture. This project serves as a technical showcase for scalable, maintainable, and highly auditable enterprise software.

🏛️ Architecture Overview
The system is divided into four decoupled layers following Uncle Bob's Clean Architecture principles. This ensures that the core business logic remains independent of the database, UI, and external frameworks.

Domain: Plain Old CLR Objects (POCOs) representing the business core (Orders, Pizzas, Customers).

Application: Orchestrates business use cases using the Action/Query Pattern (similar to MediatR but more lightweight).

Infrastructure: Implementation of data persistence using EF Core and SQL Server.

API: RESTful entry points with centralized error handling and JWT-ready security.

🚀 Key Senior Features
Idempotency Protection: Prevents duplicate charges by validating a unique IdempotencyKey at the database level.

Atomic Transactions: Uses IDbContextTransaction to ensure that Orders, Items, and History logs are saved together or not at all.

Global Exception Middleware: Centralized error handling that returns consistent, professional JSON responses.

Soft Deletes: Implemented via EF Core Global Query Filters to preserve historical data integrity.

Audit Logging: Every order transition (Pending -> Paid -> Refunded) is automatically tracked in the OrderHistory table.

🛠️ Tech Stack
Backend: .NET 8, C#, EF Core

Database: SQL Server

Validation: FluentValidation

Documentation: Swagger / OpenAPI

Architecture: DDD (Domain Driven Design) & CQRS (Command Query Responsibility Segregation)

🚦 Getting Started
1. Prerequisites
.NET 8 SDK

SQL Server (LocalDB or Express)

2. Database Setup
Bash

# Apply migrations to create the database schema
dotnet ef database update --project AltioraPizza.Infrastructure --startup-project AltioraPizza.Api
3. Run the API
Bash

dotnet run --project AltioraPizza.Api
The API will be available at https://localhost:5001/swagger.

🧑‍💻 Developed by
Luis Reales - Systems Engineer

GitHub: luisreales

Location: Barranquilla, Colombia 🇨🇴