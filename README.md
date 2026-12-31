# Retention

Retention is a .NET 10 Web API for customer retention. It stores contracts and their history, promotions and eligibility rules, personalized offers, and communication history. EF Core Code First migrations define the PostgreSQL schema.

## Solution structure

- [Core](src/Retention.Core) contains the customer model and business types.
- [Application](src/Retention.Application) defines the [repository interface](src/Retention.Application/Interfaces/Repositories/ICustomerRepository.cs) and handles [customer lookup](src/Retention.Application/Customers/Queries/GetCustomerById) using MediatR. Customer [DTOs](src/Retention.Application/Customers/Dtos), [queries](src/Retention.Application/Customers/Queries) and [commands](src/Retention.Application/Customers/Commands) have separate folders.
- [Infrastructure](src/Retention.Infrastructure) implements the [customer repository](src/Retention.Infrastructure/Persistence/Repositories/CustomerRepository.cs) and PostgreSQL persistence.
- [Api](src/Retention.Api) hosts the [customers controller](src/Retention.Api/Controllers/CustomersController.cs) and configures dependency injection.
- [Integration tests](tests/Retention.IntegrationTests) exercise the HTTP route with TestServer and EF Core InMemory. Run them with `dotnet test Retention.sln`. They do not require PostgreSQL.

## Getting started

Install the .NET 10 SDK and start PostgreSQL. Deployment has been tested on PostgreSQL 14.15 and 17.2.

Create an empty database named `Retention` in pgAdmin or with `createdb -h localhost -U your_user Retention`. The database role needs permission to create schema objects and install the `btree_gist` extension if it is missing.

The default connection is defined in [appsettings.json](src/Retention.Api/appsettings.json). To specify your PostgreSQL role or a password, create `src/Retention.Api/appsettings.Local.json` with your connection string. Git ignores this local file.

```json
{
  "ConnectionStrings": {
    "Retention": "Host=localhost;Port=5432;Database=Retention;Username=your_user"
  }
}
```

Run the following command from the project root.

```bash
dotnet run --project src/Retention.Api -- --seed
```

The `--seed` command applies the schema migrations and then populates the empty database. To apply migrations without sample data, run `dotnet run --project src/Retention.Api -- --migrate`.

The sample data includes 30 customers, 5 service types, 65 contracts, 10 promotions, 20 offers, 42 communications, and 40 delivery attempts. The contract archive is populated when rows are deleted from `Contracts`.

## Customer lookup

Start the API from the repository root with `dotnet run --project src/Retention.Api --launch-profile http`. Starting the server does not migrate or seed the database.

To get an existing ID in pgAdmin, run

```sql
SELECT "CustomerId" FROM "Customers" LIMIT 1;
```

Set `@customerId` in [Retention.Api.http](src/Retention.Api/Retention.Api.http) to that value and send `GET /api/customers/{id}`. An existing customer returns HTTP 200 with `customerId`, `firstName`, `lastName` and `status`. A missing customer returns HTTP 404. The development profile exposes [OpenAPI](http://localhost:5022/openapi/v1.json).

In Development, open [Scalar](http://localhost:5022/scalar/) to try both customer endpoints. Send `POST /api/customers` with the following sample body, then use the returned `customerId` in the GET request.

```json
{
  "firstName": "Anna",
  "lastName": "Test",
  "dateOfBirth": "1990-01-01",
  "address": "Test Street",
  "email": "anna@example.com"
}
```

Successful creation returns HTTP 201 with the new customer and a `Location` header. Omit the email without providing a phone number to try HTTP 400 validation. The MediatR logging behavior records the request type, outcome and elapsed time including validation.

Authentication is not configured. Use local sample data for development.

## Contract cancellation

Apply migrations before starting the API. Send `POST /api/contracts/{id}/cancel` without a body to cancel one active contract during its service period. The endpoint returns 204 on success, 404 for an unknown ID and 409 if the contract is not currently active. It keeps the contract and sets its cancellation date to the current UTC date.

PostgreSQL maintains the stored customer status when contracts change. A customer is active while at least one contract has status `Active` and satisfies `StartDate <= today < EndDate`. The API checks for date changes at startup and at midnight UTC. If the API is offline across midnight, the next startup reconciles the stored statuses. The migration also reconciles existing customers.

## Check migrations

With the EF Core 10 CLI installed, run these checks from the repository root.

```bash
dotnet ef migrations list --no-connect --project src/Retention.Infrastructure --startup-project src/Retention.Api
dotnet ef migrations has-pending-model-changes --project src/Retention.Infrastructure --startup-project src/Retention.Api
```

## Inspecting the database

In pgAdmin, open **Databases → Retention → Schemas → public → Tables**. The schema contains 11 application tables and the `__EFMigrationsHistory` table, which records the migrations EF Core has applied.

## Project files

- [ER diagram and database rules](docs/ER.md)
- [Entities](src/Retention.Core/Entities) and [enums](src/Retention.Core/Enums)
- [DbContext](src/Retention.Infrastructure/Persistence/RetentionDbContext.cs) and [EF Core configurations](src/Retention.Infrastructure/Persistence/Configurations)
- [Migrations](src/Retention.Infrastructure/Persistence/Migrations) and [sample data](src/Retention.Infrastructure/Persistence/Seed/Seed.sql)
- [Promotion eligibility reference](docs/PromotionEligibility.md)

The schema supports storing eligibility rules, offers, and delivery results. Automatic offer selection and notification delivery are planned application features.
