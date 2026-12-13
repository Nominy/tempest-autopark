# Tempest Autopark

Tempest Autopark is a .NET 8 WPF desktop app for managing an autopark / car dealership MySQL database. It includes CRUD screens, Russian UI labels, reports, deterministic seed data, and a Dockerized MySQL setup so the project can run without using a local MySQL installation.

## Requirements

- Windows 10/11
- .NET 8 SDK with Windows Desktop workload support
- Docker Desktop
- Git

## Quick Start

```powershell
git clone https://github.com/Nominy/tempest-autopark.git
cd tempest-autopark

docker compose up -d
dotnet restore TempestAutopark.sln
dotnet test TempestAutopark.sln
dotnet run --project TempestAutopark\TempestAutopark.csproj
```

The app ships with `TempestAutopark/config.json` configured for the Docker database:

```json
{
  "Host": "localhost",
  "Port": 3307,
  "User": "root",
  "Password": "tempest",
  "Database": "tempest_autopark"
}
```

## Expert car selection

Open **Экспертный подбор** and set a budget in whole rubles, driving scenario, priority, gearbox and whether to include electric cars. **Подобрать** checks current stock and ranks up to five cars. Select a car to see its VIN, dealership and the points earned or missed for each rule. Scores measure the stated preferences, not the probability of a good purchase. No additional services or database migrations are required.

## Database

Docker starts MySQL 8.4 on host port `3307` and imports:

- `Database/schema.sql`
- `Database/seed.sql`

The default database name is `tempest_autopark`. The root password is `tempest`; a secondary user `tempest_user` with password `tempest` is also created by Docker.

To reset the database to the seeded coursework data:

```powershell
docker compose down -v
docker compose up -d
```

The SQL scripts explicitly initialize UTF-8/utf8mb4 client settings. If Russian text ever appears as mojibake, reset the Docker volume with the commands above so MySQL re-imports the fixed scripts.

## Project Layout

- `TempestAutopark` - WPF desktop shell and views.
- `TempestAutopark.Core` - models, repositories, config, and database-facing logic.
- `TempestAutopark.Tests` - unit tests for config, repositories, reports, and error translation.
- `Database` - MySQL schema and deterministic seed data.
- `docs` - coursework notes and report-friendly project description.

## Notes

The old `example/` WinForms project is intentionally ignored. It was used only as a reference while building this WPF/MySQL app and is not required for bootstrap, build, test, or runtime.
