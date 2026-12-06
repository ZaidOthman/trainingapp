# Operational Runbook - GCE Soft Training App
NOS: TECDT510405 - Performance Criterion 6

How to run, check and repair the app. Use the **triage tool first**: `./scripts/triage.sh` (it points to the procedure below).

## 1. Service overview
| Item | Value |
|------|-------|
| What it is | ASP.NET Core 8 MVC web app with SQL Server (users, products, employees, role-based menu) |
| Run modes | A) `dotnet run` on the laptop: http://localhost:5080, database container `sqlserver2` (port 1434). B) `docker compose`: http://localhost:5081, containers `trainingapp-app-1` and `trainingapp-db-1` |
| Health | `/health/live` (alive), `/health/ready` (database reachable), `/metrics` (SLIs) |
| SLOs | availability 99.5 %, p95 latency < 500 ms (`docs/OBSERVABILITY_SLO.md`) |
| Logs | terminal of `dotnet run`; `docker compose logs app` (JSON lines) |

## 2. Routine operations
| Task | Command |
|------|---------|
| Start (mode A) | `sudo -v` then `sudo docker start sqlserver2`, wait 20 s, `cd TrainingApp && dotnet run` |
| Start (mode B) | `./scripts/setup_env.sh` (once), `docker compose up -d --build` |
| Stop (mode B) | `docker compose down` |
| Is it healthy? | `curl -s localhost:5080/health/ready` (or port 5081) |
| Weekly patch check | `./scripts/patch_check.sh` |

## 3. Procedures

### R-01  Database is down  (readiness returns 503, container stopped)
1. Run `./scripts/triage.sh`. Confirm it says "database container is not running".
2. Mode A: `sudo docker start sqlserver2` - Mode B: `docker compose start db`.
3. Wait up to 60 s for SQL Server to finish starting (`sudo docker logs sqlserver2 --tail 20`).
4. Check `curl localhost:5080/health/ready` returns 200 and sign in once to confirm.
5. If it does not recover in 5 minutes -> escalate (see `docs/ONCALL.md`).

### R-02  The app itself does not answer (`/health/live` fails)
1. Mode A: look at the terminal where `dotnet run` runs; restart it with `Ctrl+C` then `dotnet run`.
2. Mode B: `docker compose ps`, then `docker compose logs app --tail 50`, then `docker compose restart app`.
3. "Port already in use": another program uses the port; change `applicationUrl` in `TrainingApp/Properties/launchSettings.json`.
4. "No EF Core migration found": `cd TrainingApp` then `dotnet ef migrations add InitialCreate`.

### R-03  App is up but cannot connect to the database ("Login failed for user 'sa'", error 18456)
1. The password in the connection string does not match the container's password.
2. Mode A: fix the password in `TrainingApp/appsettings.Development.json`. Mode B: compare `.env` with the running db container; if the volume was created with an older password, remove it: `docker compose down -v` (**deletes the data**) and start again.
3. "network-related error, error 40" means the database container is stopped -> R-01.

### R-04  SLO problem (many errors or slow pages)
1. `curl -s localhost:5080/metrics` - check `availabilityMet` and `latencyMet`.
2. Look for errors in the logs (`Database save failed`, `Login failed because of a system error`).
3. Run `python3 scripts/load_test.py ...` to see whether it is load-related.
4. Check container resources: `sudo docker stats --no-stream` (is memory near the limit?).
5. If caused by a new release -> roll back (R-05).

### R-05  Roll back to the previous release
1. Find the previous image tag (commit hash) in the GitHub "Packages" page or `docker images`.
2. Stop the current app container and start the previous tag:
   `docker compose down` then change `image:` in `docker-compose.yml` to the previous tag, `docker compose up -d`.
3. Verify with `curl localhost:5081/health/ready` and a sign-in.
4. Open an incident record (`docs/incidents/`) and a change entry (`docs/CHANGE_CONTROL.md`).

### R-06  Start from a clean database (data loss!)
`docker compose down -v` then `docker compose up -d --build` - migration and starter data are applied automatically.
Never do this when the data matters.

## 4. Known demo logins
admin / manager / staff - the passwords are in `docs/USER_GUIDE.md`. They are demo data only (TD-03).
