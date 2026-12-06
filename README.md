# GCE Soft Training App - Month 5: Test, Deploy and Maintain (version 1.1.0)
NOS: Test, Deploy, and Maintain Full Stack Applications (TECDT510405). Everything from month 4 still works the same way.

## Month 5 quick start (Ubuntu)
```bash
cd TrainingApp_Project
chmod +x scripts/*.sh scripts/*.py
sudo -v

# 1. Run every automated check (build, tests, coverage, vulnerable packages, policy rules)
./scripts/run_all_checks.sh

# 2. Start the database and the app as before (see Docker_and_Startup_Notes.md), then in a second terminal:
python3 scripts/load_test.py --url http://localhost:5080/Account/Login --requests 200 --concurrency 10
curl -s http://localhost:5080/metrics

# 3. Run the whole stack in Docker (app + database) on port 5081
./scripts/setup_env.sh
docker compose up -d --build
docker compose ps
```
The local database password for `dotnet run` is now in `TrainingApp/appsettings.Development.json` (not committed to Git).

| Folder / file | What it is |
|---------------|------------|
| `Dockerfile`, `docker-compose.yml`, `.env.example` | containers and Infrastructure as Code |
| `.github/workflows/ci.yml`, `.github/dependabot.yml` | pipeline with quality gates, approval, weekly dependency updates |
| `scripts/` | quality gates, load test, triage, incident drill, patch, debt and cost reports |
| `docs/` | strategy, runbook, on-call, incidents, debt register, architecture, change control, cost, GitHub setup, evidence checklist |
| `TrainingApp/Observability/` | request metrics (SLIs) and security headers |

Start with `docs/GITHUB_SETUP.md` (pipeline) and `docs/EVIDENCE_CHECKLIST.md` (screenshots).

---

# GCE Soft Training App - Secure Login and Role-Based Access
ASP.NET Core 8 MVC + Entity Framework Core + SQL Server. Month 4 project.

## Folder map
```
TrainingApp_Project/
  TrainingApp/         the web application
    Common/            constants and BusinessRuleException
    Entities/          classes that mirror the database tables
    Data/              AppDbContext and DbSeeder (starter data)
    Models/            page models with validation + MappingExtensions
    Services/          business logic (interfaces + classes)
    Controllers/       Account, Home, Products, Employees, Users (+ BaseController)
    Views/             pages (Razor)
  TrainingApp.Tests/   automated tests (xUnit)
  docs/                plan, algorithms, standards, test/bug log, release notes, user guide
```

## What you need (Ubuntu)
1. **.NET 8 SDK**
   ```bash
   sudo apt-get update
   sudo apt-get install -y dotnet-sdk-8.0
   dotnet --version        # must start with 8
   ```
2. **EF Core tool**
   ```bash
   dotnet tool install --global dotnet-ef --version 8.*
   export PATH="$PATH:$HOME/.dotnet/tools"      # add this line to ~/.bashrc too
   ```
3. **SQL Server.** If you already have one running, skip to step "Connection string".
   Otherwise start one with Docker:
   ```bash
   sudo docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" \
     -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
   ```
   Next time use `sudo docker start sqlserver`.

## Connection string
Open `TrainingApp/appsettings.json` and make sure it matches your SQL Server (server, user, password).
The app uses a **new database called `TrainingDB_Month4`**, so your old `TrainingDB` is not touched.

## Run it
```bash
cd TrainingApp_Project/TrainingApp
dotnet restore
dotnet build
dotnet ef migrations add InitialCreate     # creates the Migrations folder (once)
dotnet run                                  # creates the database, seeds data, starts the site
```
Open **http://localhost:5080**

## Demo accounts (seeded)
| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123 | Admin |
| manager | Manager@123 | Manager |
| staff | Staff@123 | Staff |

## Run the tests
```bash
cd TrainingApp_Project
dotnet test TrainingApp.Tests
```

## Open in VS Code
```bash
cd TrainingApp_Project
code .
```
Install the "C# Dev Kit" (or "C#") extension when VS Code asks.

## If something fails
| Problem | Fix |
|---------|-----|
| `No project was found` on `dotnet ef` | You are in the wrong folder. `cd TrainingApp` first |
| `No EF Core migration found` when running | Run the `dotnet ef migrations add InitialCreate` step |
| Cannot connect to SQL Server | Check Docker is running (`sudo docker ps`) and the password in appsettings.json |
| Port already in use | Change `applicationUrl` in `TrainingApp/Properties/launchSettings.json` |
| Build errors | Copy the full error text and send it to Claude |
