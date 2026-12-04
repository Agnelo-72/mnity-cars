# Mnity Cars

A test-drive booking platform for a car dealership group. One REST API serves a Web app and an Android app, and a separate back office manages the catalogue, customers and bookings. All of it runs on a single SQL Server database.

Built as the practical project for the Web Programming course (Computer Engineering, ISEC, 2025/26).

## What it does

| Role | Can do |
|---|---|
| **Customer** | Register (the account stays *Pending* until a staff member validates it), browse the vehicle catalogue, book a test drive on several vehicles from the same dealership, see their booking history |
| **Employee** | Manage categories, models, versions, characteristics and vehicles; set customers as active, pending or inactive; confirm or reject pending bookings; dispatch documents for confirmed bookings (simulated) |
| **Administrator** | Everything an employee does, plus create employees, assign roles, lock/unlock and delete users |

## Architecture

```mermaid
flowchart LR
    Web["Web<br/>Blazor Web"] --> RCL["Shared Razor<br/>Class Libraries"]
    App["Android app<br/>MAUI Blazor Hybrid"] --> RCL
    RCL -- "HTTPS + JWT" --> API["REST API<br/>ASP.NET Core 8"]
    API --> DB[("SQL Server<br/>LocalDB")]
    Gestao["Back office<br/>Blazor Server"] -- "EF Core" --> DB
```

- The **Web** and **Android** apps never touch the database. They call the API through an `ApiService` that lives in a shared library.
- The **back office** (Blazor Server) accesses the database directly through EF Core, as the course assignment required.
- Pages, services and the single CSS file are written once in the Razor Class Libraries and run on both the Web and the Android app. The two host projects only hold start-up code.

## Tech stack

| Area | Technology |
|---|---|
| Language / runtime | C# 12, .NET 8 |
| API | ASP.NET Core Web API, Swagger |
| Authentication | ASP.NET Core Identity, JWT (HS256, 2 hours), roles |
| Data | Entity Framework Core (Code First), migrations, SQL Server LocalDB |
| Web and back office | Blazor Web (interactive server), Blazor Server |
| Mobile | .NET MAUI Blazor Hybrid (Android) |
| Patterns | Repository pattern with interfaces, DTOs, dependency injection |

## Solution layout

| Project | Purpose |
|---|---|
| `MnityCars.Api` | REST API: controllers, repositories, JWT setup |
| `MnityCars.Data` | Entities, `DbContext`, migrations, database seeder, role constants |
| `MnityCars.Shared` | DTOs shared by the API and the clients |
| `MnityCars.Web` | Web host (start-up only) |
| `MnityCars.App` | MAUI host (start-up only) |
| `MnityCars.Gestao` | Back office for employees and administrators |
| `RCLComum` | Layout, shared components, session and booking-in-progress services, CSS |
| `RCLAPI` | `ApiService` (HTTP client to the API) and the API base URL |
| `RCLViaturas` | Vehicle catalogue pages |
| `RCLMarcacoes` | Login, registration, new booking and booking history pages |

## Technical decisions

- **Stateless API with JWT.** The login validates the credentials with Identity and returns a signed token with the user id, e-mail, name and roles. The API only checks the signature on each request.
- **Business rules on the server.** A booking requires an active customer, a future date, vehicles from the same dealership and vehicles available for test drive. In the back office, a booking is read again from the database before its state changes, because another employee may have changed it in the meantime.
- **Queries built in layers.** Filters, ordering and paging are added to an `IQueryable` and run in SQL, so only the rows of the current page are loaded.
- **Database integrity.** Unique indexes, `CHECK` constraints, `DeleteBehavior.Restrict` where deleting would leave orphan rows, and an idempotent seeder.

## Getting started

**Requirements:** .NET 8 SDK, SQL Server LocalDB, and Visual Studio 2022 with the *ASP.NET and web development* workload (add the *.NET Multi-platform App UI development* workload to run the Android app).

1. **Clone** the repository and open `MnityCars.sln`.
2. **Create the database.** Start `MnityCars.Gestao` once. On start-up it applies the migrations and seeds demo data (users, catalogue, dealerships, bookings). The API does not create the database.
3. **Start the API** (`MnityCars.Api`, https profile, `https://localhost:7148`). Swagger is available at `/swagger`.
4. **Start the Web app** (`MnityCars.Web`, `https://localhost:7252`) or the back office (`MnityCars.Gestao`, `https://localhost:7257`).
5. **Android emulator (optional).** The emulator's `localhost` is the emulator itself, so it cannot reach your API. Expose the API with a [Dev Tunnel](https://learn.microsoft.com/azure/developer/dev-tunnels/) (public access) and set the tunnel URL in `RCLAPI/AppConfig.cs`.

### Demo accounts

Created by the seeder for local testing only. Do not reuse these passwords anywhere else.

| Role | E-mail | Password |
|---|---|---|
| Administrator | `admin@mnitycars.pt` | `Admin@2026` |
| Employee | `funcionario@mnitycars.pt` | `Func@2026` |
| Customer (active) | `ana.ferreira@exemplo.pt` | `Cliente@2026` |
| Customer (active) | `bruno.costa@exemplo.pt` | `Cliente@2026` |
| Customer (pending) | `carla.mendes@exemplo.pt` | `Cliente@2026` |
| Customer (inactive) | `diogo.santos@exemplo.pt` | `Cliente@2026` |

The administrator and the employee sign in to the back office. Customers sign in to the Web and Android apps.

### Configuration

`MnityCars.Api/appsettings.json` contains a development-only JWT key. For anything beyond local use, set your own key (at least 32 characters) with user secrets:

```powershell
cd MnityCars.Api
dotnet user-secrets set "JWT:Key" "<your-own-long-random-key>"
```

## Known limitations and next steps

- Move the JWT key and the connection string out of `appsettings.json` into user secrets or environment variables.
- Make registration (user, role and customer) a single transaction.
- Lock the account after repeated failed sign-ins.
- Add automated tests for the controllers and repositories.
- Send the documents by e-mail; in this version the dispatch is simulated.

## Author

Agnelo Silva Baia
