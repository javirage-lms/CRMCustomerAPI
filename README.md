# Mini CRM API - Customer Management

REST API built with C#, ASP.NET Core Web API (.NET 10), Entity Framework Core, and PostgreSQL to manage customer records with full CRUD operations, input validation, and filtered search, accompanied by automated controller tests using xUnit.

## Key Features
- **Full CRUD:** Create, retrieve (single or list), update, and delete customer records.
- **Filtered Search:** Case-insensitive search by customer name or email (`ILike` in PostgreSQL).
- **Data Validation:** Email format validation, field length constraints, and duplicate email prevention (`400 Bad Request` / `409 Conflict`).
- **Versioned Migrations:** Database schema managed and versioned with Entity Framework Core.
- **Automated Testing:** Unit/controller tests with xUnit and EF Core InMemory provider.

## Tech Stack
- C# / .NET 10 (ASP.NET Core Web API)
- Entity Framework Core + Npgsql (PostgreSQL)
- OpenAPI
- xUnit + EF Core InMemory (testing)

## Project Structure
- `CRMCustomerAPI/` — ASP.NET Core Web API project.
- `CRMCustomerAPI.Tests/` — xUnit test suite.

## Prerequisites
- .NET 10 SDK
- Running PostgreSQL instance (local or containerized)
- `dotnet-ef` CLI tool (`dotnet tool install --global dotnet-ef`)

## Getting Started

Clone the repository:
```bash
git clone [https://github.com/javirage-lms/CRMCustomerAPI.git](https://github.com/javirage-lms/CRMCustomerAPI.git)
cd CRMCustomerAPI