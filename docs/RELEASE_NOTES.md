# Release Notes - GCE Soft Training App

## Version 1.1.0  (month 5 - DevOps release)  - date: ____
NOS: Test, Deploy, and Maintain Full Stack Applications (TECDT510405) - Performance Criteria 1 to 10

### Added
* Operational endpoints: `/health/live`, `/health/ready` (503 when the database is unreachable), `/metrics` (SLIs + SLO status).
* Request metrics (`RequestMetrics`) and SLO targets (availability 99.5 %, p95 500 ms).
* Security headers on every response (CSP, X-Frame-Options, X-Content-Type-Options, Referrer-Policy, Permissions-Policy).
* JSON logging for containers (`Logging__Format=json`).
* Accessibility: skip link, `main` landmark with id, labelled navigation.
* Tests: integration tests (login flow, roles, health, headers), accessibility tests, performance smoke test,
  request-metrics tests, security-header tests, and an OpenAPI contract test.
* `Dockerfile` (multi-stage, non-root, healthcheck), `docker-compose.yml` (app + SQL Server), `Dockerfile.chiseled` (experiment).
* GitHub Actions pipeline with quality gates and an approval-controlled release job; Dependabot configuration.
* Scripts: coverage gate, vulnerable-package gate, policy check, load test, triage, incident drill, patch check,
  tech-debt report, cost report, image-size comparison, run-all-checks.
* Documents: test strategy, CI/CD, security and patching, observability and SLOs, runbook, on-call, incident management,
  technical debt register, architecture, change control, cost and efficiency, GitHub setup, evidence checklist.

### Changed
* `Program.cs` now also supports an in-memory database (for tests only) and exposes `Program` to the test project.
* The SQL Server password was removed from `appsettings.json`; local development uses `appsettings.Development.json` (ignored by Git).

### Known limitations
* .NET 8 is out of support since 10 Nov 2026 (TD-01). See `docs/TECH_DEBT_REGISTER.md`.
* Demo users are seeded in every environment (TD-03).

NOS: Perform coding for simple business problems (TECHDUCO1) - Performance Criteria 4 and 7

The application was built and checked in stages (stepwise refinement). Each stage was run and tested
before the next one was added.

## Version 1.0.0  (final of month 4)  - date: ____
### Stage 1 - Password hashing (v0.1)
* Added `PasswordService` (PBKDF2, SHA-256, random salt).
* Added unit tests for hashing and verifying.

### Stage 2 - Sign in and sign out (v0.2)
* Added `AuthService`, `AccountController`, cookie authentication, login page.
* Wrong username and wrong password give the same message.
* Disabled users cannot sign in.

### Stage 3 - Role-based menu and page protection (v0.3)
* Added `Role_Sidebar` table, `SidebarService`, shared sidebar partial view.
* Added `BaseController` ([Authorize] + role check) and the Access denied page.

### Stage 4 - Service layer and error handling (v0.4)
* Moved logic out of controllers into services with interfaces.
* Added `BusinessRuleException`, friendly messages, logging and a global error page.

### Stage 5 - CRUD pages and dashboard (v1.0)
* Products, Employees, Users: list, add, edit, delete, with validation.
* Dashboard: counts, low-stock count, total inventory value.

## Requirements
* .NET 8 SDK, SQL Server 2019 or newer (a Docker container is fine), a modern browser.

## Known limitations
* A disabled user who is already signed in stays signed in until the cookie expires (30 minutes).
* Demo passwords are seeded for admin, manager and staff. Change them before real use.
* No password reset and no two-factor sign-in yet.
* Client-side (browser) validation scripts are not included; validation runs on the server.

## Next version ideas
Role management page, audit log, password reset, soft delete for users and employees.
