# ElectroScan AI

AI-Powered Electrical Intelligence Platform — for electricians, companies, clients, and administrators.

## Tech Stack
- ASP.NET Core 8 MVC (Razor views, no UI framework dependency)
- Entity Framework Core with SQLite by default / SQL Server switchable
- Cookie authentication with role-based authorization (Admin, Electrician, Company, Client)
- Custom design system in `wwwroot/css/site.css` (self-hosted Inter + Space Grotesk, inline SVG icon sprite)

## Requirements
- .NET 8 SDK

## Run Locally

From the repository root:

```bash
dotnet restore
dotnet run
```

The app starts on **http://localhost:3000** (see `Properties/launchSettings.json`).
To use another port: `dotnet run --urls http://localhost:8080`.

The SQLite database (`electroscann.db`) is created and seeded automatically on first run with
realistic demo data (users, jobs, applications, scans, payments, messages).

### Using SQL Server instead

In `appsettings.json` set:

```json
"Database": { "Provider": "SqlServer" },
"ConnectionStrings": { "DefaultConnection": "Server=...;Database=ElectroScan;..." }
```

## Default Seeded Accounts

| Role          | Email                        | Password          |
|---------------|------------------------------|-------------------|
| Admin         | admin@electroscann.ai        | Admin123!         |
| Electrician   | electrician@electroscann.ai  | Electrician123!   |
| Company       | company@electroscann.ai      | Company123!       |
| Client        | client@electroscann.ai       | Client123!        |

## Project Layout

```
Controllers/        Home, Account, AIScan, Calculator, Jobs, Dashboard, Portal
Models/             Entities, Enums, ViewModels
Data/               DbContext, schema seeding and volume seeding
Services/           PBKDF2 password hashing
Views/              Shared layouts/partials, Home, Account, Dashboard, Portal, Jobs, AIScan, Calculator
wwwroot/            CSS design system, JS behaviours, fonts, images, favicon
```

## Features
- Public marketing site (Home, Services, Pricing, FAQ, Contact)
- Role-aware dashboards with KPIs, tables, filters and charts
- AI panel scan with scored, printable inspection report and history
- Wire/load calculator with voltage-drop and protective-device sizing
- Job marketplace: post a job, browse, apply, manage applicants and my jobs
- Talent directory, messaging, notifications and subscription management
- Admin console: users, electricians, companies, jobs, scans, revenue, subscriptions, settings
