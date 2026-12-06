# Evidence checklist - NOS TECDT510405 (take screenshots into one Word file)
Name each screenshot with the code in the first column (for example `P1-a.png`) so Claude can match it to the criterion.
**Hide passwords** (the `.env` file, `appsettings.Development.json`, connection strings) before you capture anything.

| Code | Criterion | What to run / open | What the screenshot must show |
|------|-----------|--------------------|-------------------------------|
| P1-a | P1 Test strategy | `dotnet test TrainingApp.Tests` | total / succeeded / failed lines (all passed) |
| P1-b | P1 | open `docs/TEST_STRATEGY.md` in VS Code | the test levels table |
| P1-c | P1 Performance | `python3 scripts/load_test.py --url http://localhost:5080/Account/Login --requests 200 --concurrency 10` (app running) | the full output with MET lines |
| P1-d | P1 Accessibility | the `AccessibilityTests` lines in the test output, or `dotnet test --filter AccessibilityTests` | 3 accessibility tests passed |
| P2-a | P2 Quality gates locally | `./scripts/run_all_checks.sh` | the SUMMARY block |
| P2-b | P2 Pipeline | GitHub -> Actions -> latest run | all jobs green, job graph visible |
| P2-c | P2 Approval control | the run while it waits at `release` | "Waiting for review / Review deployments" |
| P2-d | P2 Approval | after you press Approve | the job running or green |
| P2-e | P2 Gate really blocks | (optional, only if you really do it) push a deliberate failing test on a branch | red run - then delete the branch |
| P3-a | P3 Containers | `docker compose up -d --build` then `docker compose ps` | `db` and `app` both "healthy" |
| P3-b | P3 IaC | VS Code: `docker-compose.yml` and `Dockerfile` | the files (password is a `${...}` reference) |
| P3-c | P3 Policy validation | `python3 scripts/policy_check.py` | "12 of 12 rules passed" |
| P3-d | P3 Image scan | GitHub run -> the Trivy step | scan result |
| P4-a | P4 Runtime security | `docker compose exec app id` | uid 1654 (user `app`), not root |
| P4-b | P4 Headers | `curl -I http://localhost:5081/Account/Login` | the security headers |
| P4-c | P4 Patch management | `./scripts/patch_check.sh` | the report output |
| P4-d | P4 | `docs/SECURITY_AND_PATCHING.md` patch log filled in | your real entries |
| P4-e | P4 | GitHub -> Pull requests (Dependabot) or Security tab | Dependabot enabled / its PRs |
| P5-a | P5 Health | browser: `http://localhost:5081/health/ready` | JSON "ready" |
| P5-b | P5 Metrics | browser: `http://localhost:5081/metrics` after the load test | SLIs and `availabilityMet` / `latencyMet` |
| P5-c | P5 Logs | `docker compose logs app --tail 10` | JSON log lines |
| P5-d | P5 SLO doc | `docs/OBSERVABILITY_SLO.md` | SLI/SLO tables |
| P6-a | P6 Runbook | `docs/RUNBOOK.md` | procedures R-01 to R-06 |
| P6-b | P6 On-call | `docs/ONCALL.md` | severity table + escalation path |
| P7-a | P7 Detection | during the drill: browser at `/health/ready` showing 503 | the 503 JSON |
| P7-b | P7 Triage | the drill terminal after the triage step | triage output with "LIKELY CAUSE" |
| P7-c | P7 Recovery | the drill terminal at the end | MTTD / MTTR line |
| P7-d | P7 Review | `docs/incidents/DRILL-<date>.md` with sections 4 and 5 completed | your written review |
| P8-a | P8 Signals | `./scripts/tech_debt_report.sh` | the report output |
| P8-b | P8 Register | `docs/TECH_DEBT_REGISTER.md` | register table with scores |
| P9-a | P9 Docs | `docs/ARCHITECTURE.md`, `docs/CHANGE_CONTROL.md` | both files |
| P9-b | P9 API docs | `docs/openapi.json` + the test `OpenApiContractTests` passing | file and passing test |
| P10-a | P10 Size | `./scripts/compare_image_sizes.sh` | both sizes |
| P10-b | P10 Resources | `./scripts/cost_report.sh` | idle vs load table |
| P10-c | P10 Proposals | `docs/COST_EFFICIENCY.md` with measured values filled in | table |

## Honesty rules (from the playbook)
* Only report what really happened. If a step fails, keep the real error in the bug log (`docs/04_Testing_and_Bug_Log.md`).
* If you skip the GitHub approval step, tell Claude and the report will describe the local gates instead.
