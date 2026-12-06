# Architecture Documentation
NOS: TECDT510405 - Performance Criterion 9 (also supports NOS 2, criterion P10)

## 1. System context
```
Browser (user)
    |  HTTP (port 5080 with dotnet run, 5081 with Docker)
    v
+---------------------------- TrainingApp (ASP.NET Core 8 MVC) ----------------------------+
|  Request pipeline: security headers -> request metrics -> error handler -> static files   |
|                    -> routing -> authentication -> authorization -> MVC / operational      |
|                       endpoints (/health/live, /health/ready, /metrics)                   |
|                                                                                           |
|  Controllers (Account, Home, Products, Employees, Users)  --BaseController checks role-->  |
|        |                                                                                  |
|  Services (interfaces + classes: Auth, Password, Sidebar, Product, Employee, User, Dash)  |
|        |                                                                                  |
|  AppDbContext (EF Core)  <-- migrations, DbSeeder                                         |
+-------------------------------------------|-----------------------------------------------+
                                            | SQL (TDS, port 1433 inside Docker / 1434 host)
                                            v
                                   SQL Server 2022 (database TrainingDB_Month4 or TrainingDB_Compose)
```

## 2. Layers
| Layer | Folder | Rule |
|-------|--------|------|
| Entities | `Entities/` | mirror the database tables |
| Models | `Models/` | shaped for pages and validation |
| Data | `Data/` | `AppDbContext`, seeder |
| Services | `Services/` | business rules; controllers contain no business logic |
| Controllers | `Controllers/` | receive request, call a service, return a view |
| Observability | `Observability/` | `RequestMetrics` (SLIs), `SecurityHeaders` |
| Views | `Views/` | Razor pages, shared layout with skip link and labelled menu |

## 3. Deployment view
| Environment | How | URL |
|-------------|-----|-----|
| Developer | `dotnet run` + SQL Server container `sqlserver2` | http://localhost:5080 |
| Compose | `docker compose up -d --build` (app + db, Production mode, JSON logs) | http://localhost:5081 |
| Registry | image pushed by the `release` job after approval | `ghcr.io/<owner>/trainingapp` |

## 4. Configuration
| Setting | Where | Notes |
|---------|-------|-------|
| `ConnectionStrings:TrainingDb` | `appsettings.Development.json` (local, not in Git) / env var `ConnectionStrings__TrainingDb` (Docker) | secrets never in Git |
| `Logging:Format` | `appsettings.json` / env var `Logging__Format` | `json` in Docker |
| `ASPNETCORE_ENVIRONMENT` | launch settings / compose | Development or Production |
| SLO targets | `Common/AppConstants.cs` | availability 99.5 %, p95 500 ms |

## 5. API documentation
The operational endpoints are described in `docs/openapi.json` (OpenAPI 3). A test (`OpenApiContractTests`) fails when
the file and the real application disagree, so the documentation cannot silently go out of date.

| Endpoint | Purpose | Success | Failure |
|----------|---------|---------|---------|
| GET `/health/live` | process alive | 200 | - |
| GET `/health/ready` | database reachable | 200 | 503 |
| GET `/metrics` | SLIs and SLO status | 200 | - |

## 6. Decisions and their reasons
| Decision | Reason |
|----------|--------|
| Controllers -> services -> DbContext | logic can be tested without a web server |
| Health + metrics endpoints implemented in the app (no extra NuGet package) | fewer dependencies to patch |
| Compose for Infrastructure as Code | one readable file that anyone can run; no cloud account needed |
| Secrets from `.env` | keeps passwords out of Git and out of images |
| `dotnet run` and Docker both supported | quick development and a production-like check |
