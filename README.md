# Backend Portfolio

A food delivery backend in C# and SQL Server, built step by step.

## Requirements

- The .NET 10 SDK
- SQL Server 2025 on Windows, or SQL Server 2022 in Docker on a Mac
- The EF Core tools: `dotnet tool install --global dotnet-ef --version "10.0.*"`

## Run it

1. Clone this repository.
2. Copy `OnMyWay.Api/appsettings.Example.json` to `OnMyWay.Api/appsettings.json`, and `OnMyWay.Seeder/appsettings.Example.json` to `OnMyWay.Seeder/appsettings.json`. Write your own connection string into both.
3. Build the database from the migrations, at the root of the repository: `dotnet ef database update --project OnMyWay.Data --startup-project OnMyWay.Api`
4. Fill it with sample data, at the root of the repository: `dotnet run --project OnMyWay.Seeder`. The Seeder writes only into an empty database and takes about 3 minutes (190s) for ~3.05 million rows.
5. Start the API, at the root of the repository: `dotnet run --project OnMyWay.Api`. Then open `/swagger`, on the port that it prints.

## Credits

Routes come from OSRM, on the server routing.openstreetmap.de. Map data © OpenStreetMap contributors: https://www.openstreetmap.org/copyright
