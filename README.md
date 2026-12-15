# Mini CRM API - Customer Management

REST API built with **C#**, **ASP.NET Core Web API (.NET 10)**, **Entity Framework Core**, and **PostgreSQL** to manage customer records with full CRUD operations, input validation, and filtered search.

## Key Features

* **Full CRUD:** Create, retrieve (single or list), update, and delete customer records.
* **Filtered Search:** Case-insensitive search by customer name or email (`ILike` in PostgreSQL).
* **Data Validation:** Email format validation, field length constraints, and duplicate email prevention (`400 Bad Request` / `409 Conflict`).
* **Versioned Migrations:** Database schema managed and versioned with Entity Framework Core.

## Tech Stack

* C# / .NET 10 (ASP.NET Core Web API)
* Entity Framework Core + Npgsql (PostgreSQL)
* OpenAPI

## Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Running PostgreSQL instance (local or containerized)
* `dotnet-ef` CLI tool (`dotnet tool install --global dotnet-ef`)

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/YOUR_USERNAME/CRMCustomerAPI.git](https://github.com/YOUR_USERNAME/CRMCustomerAPI.git)
   cd CRMCustomerAPI