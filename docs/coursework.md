# Tempest Autopark coursework notes

## Purpose

Tempest Autopark is a WPF desktop application for managing a MySQL database for an автопарк / car dealership network. It covers suppliers, dealerships, employees, cars, sales, service history, expenses, and reports.

## Database

Import order:

1. `Database/schema.sql`
2. `Database/seed.sql`

The seed script creates a deterministic dataset: 20 suppliers, 5 dealerships, 50 employees, 150 customers, 40 models, 1000 cars, 260 sales, 320 service records, and 120 expenses.

## Application

The app reads `config.json` from the executable folder. The default config targets the Docker MySQL service on `localhost:3307`, user `root`, password `tempest`, database `tempest_autopark`.

Docker quick start:

```powershell
docker compose up -d
dotnet run --project TempestAutopark\TempestAutopark.csproj
```

To reset the seeded database:

```powershell
docker compose down -v
docker compose up -d
```

The SQL scripts set `SET NAMES utf8mb4` before inserting Russian text. If the UI ever shows mojibake such as `ÐŸÐ¾...`, reset the Docker volume with the commands above so MySQL re-imports the fixed seed scripts.

Main screens:

- Dashboard: totals for cars, inventory value, sales revenue, and salary fund.
- Cars: CRUD plus filters by brand, supplier, dealership, status, year, and price.
- Expert selection: a rule-based consultation using the buyer's answers and current stock. Only available, unsold cars within budget and matching the gearbox and electric vehicle constraints qualify. The driving scenario determines two rules (35 and 20 points), the buyer's priority one rule (30). Mileage starts at 15 points and loses one per full 10,000 km, down to zero. The five highest scores are shown with the reasoning for each rule. Ties favor lower price, then lower mileage, then VIN. The score is a heuristic, not a vehicle inspection.
- Suppliers, Dealerships, Employees, Sales, Service: table CRUD screens.
- Reports: SQL aggregate reports for inventory, sales, suppliers, salaries, and profit.
- Settings: edit and test the MySQL connection.

## Key SQL examples

- `CarQueries.BuildListQuery` builds the car filter query with parameters instead of string interpolation.
- `ReportsRepository.GetReportsAsync` contains aggregate report queries for the report section.
- `SaleRepository.SaveAsync` inserts or updates a sale and marks the sold car as `Продан`.
