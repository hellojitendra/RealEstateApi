# RealEstateApi

RealEstateApi is a simple ASP.NET Core Web API for demonstrating basic CRUD operations for properties, categories and users. The project uses Entity Framework Core for data access and JWT for authentication.

## Prerequisites
- .NET 10 SDK
- LocalDB or SQL Server for local development
- (Optional) Visual Studio 2022/2026 or VS Code

## Quick start (local)
1. Clone the repository
2. Open the solution in Visual Studio or use the CLI
3. Update `appsettings.json` if you want to use a different database connection string (the project defaults to `(localdb)\\mssqllocaldb`).
4. Restore packages: `dotnet restore`
5. Apply EF Core migrations and create the database:

   Using CLI:
   - `dotnet tool install --global dotnet-ef` (if not already installed)
   - `dotnet ef database update`

6. Run the application:
   - `dotnet run` or via Visual Studio

The application will seed sample data on startup if the database is empty (development environment).

## Seed data
Seed data is implemented in `RealEstateApi/Data/SeedData.cs`. For convenience there is also an SQL seed script at `scripts/seed.sql` that can be used to populate the database directly.

## Postman collection
Import `postman/RealEstateApi.postman_collection.json` into Postman. The collection contains sample requests for registering a user, logging in and calling protected endpoints. The `Login` request returns a JWT which you can paste into the `Authorization: Bearer <token>` header for other requests.

## EF Core / Migrations
To create a new migration:

1. Install the EF CLI if needed: `dotnet tool install --global dotnet-ef`
2. Add a migration: `dotnet ef migrations add YourMigrationName`
3. Apply migrations: `dotnet ef database update`

If you need to reset the database locally you can drop the database and run `dotnet ef database update` again.

## Notes
- Do not commit production connection strings or secrets. The project uses `appsettings.json` for a default local connection; replace it with your own settings as needed.
