# TravelApp
[![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=Cecilia321_PBA-Softwarequality-TravelDB&metric=alert_status&token=4e17435028a4649380b7b688e9bb662e81314b81)](https://sonarcloud.io/summary/new_code?id=Cecilia321_PBA-Softwarequality-TravelDB)  [![Coverage](https://sonarcloud.io/api/project_badges/measure?project=Cecilia321_PBA-Softwarequality-TravelDB&metric=coverage&token=4e17435028a4649380b7b688e9bb662e81314b81)](https://sonarcloud.io/summary/new_code?id=Cecilia321_PBA-Softwarequality-TravelDB) [![Lines of code](https://sonarcloud.io/api/project_badges/measure?project=Cecilia321_PBA-Softwarequality-TravelDB&metric=ncloc&token=4e17435028a4649380b7b688e9bb662e81314b81)](https://sonarcloud.io/summary/new_code?id=Cecilia321_PBA-Softwarequality-TravelDB)

TravelApp lets a user keep their trips in one place. They can register, sign in, record trips and destinations, and look back at the countries and cities they have visited.

The solution is a .NET 10 Web API. The code is split in the spirit of clean architecture, with use cases grouped by feature in the style of vertical slices. SQL Server runs in Docker. The database schema is created by the setup project.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/), running before you start the database
- [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/installing-powershell-on-windows) (`pwsh`), used when the API syncs the Postman collection

Postman itself is optional. [Scalar](https://scalar.com/) is built into the API and is enough to try the endpoints in a browser. The Postman sync also expects the [Postman CLI](https://learning.postman.com/docs/developer/postman-cli/postman-cli-overview/). If `postman` is missing, the sync script tries to install Node.js and `postman-cli`.

## Documentation

System documentation lives in `TravelApp.Docs`. The documents are written in Danish.

| Document | What it covers |
| --- | --- |
| [Software Requirements Specification](TravelApp.Docs/1.%20Software%20Requirements%20Specification.md) | What the system must do |
| [Review af SRS](TravelApp.Docs/2.%20Review%20af%20SRS%20for%20TravelApp.md) | Review of the requirements |
| [Risk analysis](TravelApp.Docs/3.%20TravelApp-Risk-Analysis.md) | Risks and how they are treated |
| [Black-box analysis](TravelApp.Docs/4.%20TravelApp-Black-Box-Analysis.md) | Equivalence partitions and test cases |

## Run the project

Start the database first, then the API.

### 1. Database

`TravelDB.Setup` starts SQL Server from `compose.yaml`, waits until it accepts connections, creates `TravelAppDB` if it is missing, and applies the SQL scripts with DbUp.

From the repository root:

```bash
dotnet run --project TravelDB.Setup
```

SQL Server is published on `localhost`, port `14330`. The API already points at that server through `ConnectionStrings:TravelDb` in `TravelApp.API/appsettings.json`. The local password is the one in `compose.yaml`.

Run the setup project again after you add or change a script in `TravelDB.Setup/Scripts`. DbUp only runs scripts that have not been applied yet.

### 2. API

```bash
dotnet run --project TravelApp.API
```

Use the `https` launch profile. The app listens on:

- `https://localhost:7189`
- `http://localhost:5189`

The browser opens Scalar. Protected endpoints use a cookie, and that cookie is only sent over HTTPS, so call the API at `https://localhost:7189`.

`Program.cs` is the composition root. It registers authentication, business logic, and data access, then maps the controllers.

### 3. Try the API

**Scalar.** Open [https://localhost:7189/scalar](https://localhost:7189/scalar). The OpenAPI document is at `/openapi/v1.json`.

1. Call `POST /api/auth/register` and create a user.
2. Call `POST /api/auth/login` with the same username and password.
3. Call the other endpoints in the same browser session. The login cookie is kept for you.

`POST /api/auth/register` and `POST /api/auth/login` are anonymous. The other routes expect that cookie.

**Postman.** In Development, with `Postman:Enabled` set to `true`, the API syncs a collection named `TravelApp` when it starts. The script reads the live OpenAPI document and writes the collection under `postman/collections`. Import that collection in Postman, or open the local Postman workspace if you already use one.

The sync needs `pwsh` and a Postman workspace file at `.postman/resources.yaml`. If either is missing, Scalar still works, and the API log shows `[PostmanSync]` with the reason.

In Postman, send login first. Postman stores the session cookie and sends it on the next requests to `https://localhost:7189`.

The endpoint groups are:

| Route | Area |
| --- | --- |
| `/api/auth` | Register, login, logout |
| `/api/users` | Profile |
| `/api/trips` | Trips and their destinations |
| `/api/locations` | Countries, cities, and visit stats |
| `/api/external-locations` | City search against countries.dev |

## How the code is organized

Dependencies point toward the business logic. The API and the data access project both reference `TravelApp.BusinessLogic`. Business logic does not reference the database project. `Program.cs` is the only place that connects the three.

```text
TravelApp.API  ───────────────┐
                               ▼
                     TravelApp.BusinessLogic
                               ▲
TravelApp.DataAccess ─────────┘
```

A request comes in through a controller, a handler runs the use case, and the handler talks to the database through an interface. The SQL implementation of that interface lives in data access.

### TravelApp.API

HTTP and composition.

- Controllers are the endpoints.
- `Program.cs` builds the application and registers every layer.
- Cookie authentication and the current user live under `Auth` and `DependencyInjection`.
- `TravelExceptionFilter` turns application exceptions into HTTP responses.

### TravelApp.BusinessLogic

The application rules, independent of HTTP and SQL.

- **Handlers** are one use case each, grouped by feature: accounts, users, trips, and locations. A controller asks a handler to do the work.
- **DTOs** are the shapes shared by the API and data access.
- **Models** are the domain: user, account, trip, city, country, and continent.
- **Interfaces** are the contracts data access implements, such as the repositories and the external locations client.
- **Exceptions** describe failures the API can translate: not found, validation, conflict, and forbidden. They all derive from `TravelAppException`.

### TravelApp.DataAccess

How those contracts are fulfilled.

- `TravelDbContext` is the EF Core context for SQL Server.
- Data models map database views used by queries.
- `SQLRepositories` are the SQL implementations of the repository interfaces.
- `CountriesDevClient` calls [countries.dev](https://countries.dev/) when a feature needs city data from outside the database.

### TravelDB.Setup

A console app for the local database. It is not part of a request. It starts the container, creates `TravelAppDB`, and runs the embedded SQL scripts.

## Register a new service

Add the class in the layer that owns it, then register it in that layer's extension method within the class in `DependencyInjection/`. `Program.cs` already calls those methods.

| You want to add:            | Place it and Register in:                                                                                                                                                      |
| --------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| An endpoint                 | A controller in `TravelApp.API`. Authentication changes go in `AuthenticationExtensions`.                                                                                      |
| A use case                  | A handler under `TravelApp.BusinessLogic/Handlers`, then the matching `Register*` method in `BusinessLogicServiceCollectionExtensions`.                                        |
| Database or external access | An interface in `TravelApp.BusinessLogic` if one does not exist yet, the implementation in `TravelApp.DataAccess`, and the mapping in `DataAccessServiceCollectionExtensions`. |

Handlers and repositories are registered as **scoped services**, so each request gets its own instance.
