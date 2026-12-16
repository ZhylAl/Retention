# Retention

Retention is a database design project for customer retention. It stores contracts and their history, promotions and eligibility rules, personalized offers, and communication history. EF Core Code First migrations define the PostgreSQL schema.

## Getting started

Install the .NET 10 SDK and start PostgreSQL. Deployment has been tested on PostgreSQL 14.15 and 17.2.

Create an empty database named `Retention` in pgAdmin or with `createdb -h localhost -U your_user Retention`. The database role needs permission to create schema objects and install the `btree_gist` extension if it is missing.

The default connection is defined in [appsettings.json](appsettings.json). To specify your PostgreSQL role or a password, create an `appsettings.Local.json` file in the project root with your connection string. Git ignores this local file.

```json
{
  "ConnectionStrings": {
    "Retention": "Host=localhost;Port=5432;Database=Retention;Username=your_user"
  }
}
```

Run the following command from the project root.

```bash
dotnet run -- --seed
```

The `--seed` command applies the `InitialCreate` and `ArchiveDeletedContracts` migrations, then populates the empty database. To apply migrations without sample data, run `dotnet run -- --migrate`.

The sample data includes 30 customers, 5 service types, 65 contracts, 10 promotions, 20 offers, 42 communications, and 40 delivery attempts. The contract archive is populated when rows are deleted from `Contracts`.

## Inspecting the database

In pgAdmin, open **Databases → Retention → Schemas → public → Tables**. The schema contains 11 application tables and the `__EFMigrationsHistory` table, which records the migrations EF Core has applied.

## Project files

- [ER diagram and database rules](ER.md)
- [Entities](Models) and [enums](Enums)
- [DbContext](Data/RetentionDbContext.cs) and [EF Core configurations](Data/Configurations)
- [Migrations](Migrations) and [sample data](Data/Seed.sql)
- [Promotion eligibility reference](PromotionEligibility.md)

The schema supports storing eligibility rules, offers, and delivery results. Automatic offer selection and notification delivery are planned application features.
