# Test Strategy - GCE Soft Training App
NOS: Test, Deploy, and Maintain Full Stack Applications (TECDT510405) - Performance Criterion 1

## 1. Goal and scope
Give the team confidence that a change does not break login, role-based access, data rules or performance,
before it is released. The strategy follows the test pyramid: many fast tests at the bottom, few slow ones at the top.

## 2. Test levels
| Level | What it checks | Tool / file | Runs |
|-------|----------------|-------------|------|
| Unit | One service at a time with an in-memory database (passwords, auth, users, products, sidebar, dashboard, request metrics, security headers) | xUnit - `*ServiceTests.cs`, `RequestMetricsTests.cs`, `SecurityHeadersTests.cs` | every build, every push |
| Integration | The real app pipeline over HTTP: login form + anti-forgery token, cookie, role redirect, health endpoints, security headers | `WebApplicationFactory` - `IntegrationTests.cs` | every build, every push |
| Contract / documentation | Every endpoint in `docs/openapi.json` really exists and answers with a documented status code | `OpenApiContractTests.cs` | every build, every push |
| Accessibility (automated) | Page language, title, `main` landmark, skip link, labelled menu, a label for every form field, `alt` on images | `AccessibilityTests.cs` | every build, every push |
| Accessibility (manual) | Keyboard-only navigation, visible focus, screen reader reading order | checklist in section 5 | before each release |
| Performance (smoke) | p95 latency of 100 requests under 500 ms | `PerformanceSmokeTests.cs` | every build |
| Performance (load) | 200+ requests, 10 at a time, against the running app or container; SLO gate | `scripts/load_test.py` | CI smoke job and on demand |
| Non-functional / security | No known-vulnerable packages, deployment policy rules, image scan | `scripts/check_vulnerable_packages.sh`, `scripts/policy_check.py`, Trivy in CI | every push |

## 3. Quality gates (a change cannot be released if one fails)
1. All tests pass (unit + integration + contract + accessibility + performance smoke).
2. Line coverage is at least the configured minimum (`COVERAGE_MIN`, currently 40 %; to be raised after measuring - see TD-08).
3. No known-vulnerable NuGet package.
4. Deployment policy check passes (12 rules).
5. Container image has no CRITICAL vulnerability that has a fix.
6. Load test meets the SLOs (availability 99.5 %, p95 under 500 ms).

## 3. Test data management
* Unit and integration tests use the **EF Core InMemory** database, created fresh for each test (unit) or for each
  test class (integration), seeded by the same `DbSeeder` as the real app. No test touches the real database.
* Demo users `admin`, `manager`, `staff` come from the seeder, so tests and manual testing use the same data.

## 4. Known limits of this strategy (honest list)
* The InMemory provider does not enforce SQL constraints (CHECK, unique index). Those are enforced by SQL Server and
  are checked by the migration, not by these tests (TD-09).
* The automated accessibility checks cover only what can be read from the HTML. They are not a full WCAG audit.
* The load test runs on one machine, so the numbers describe this laptop or CI runner, not production.

## 5. Manual accessibility checklist (run before each release)
| # | Check | Pass? |
|---|-------|-------|
| 1 | Use only the Tab key: every link, button and field can be reached | |
| 2 | The focused element is always visible | |
| 3 | The "Skip to main content" link appears on the first Tab press and works | |
| 4 | Error messages on the login form are readable and next to the field | |
| 5 | Text can be zoomed to 200 % without losing content | |

## 6. How to run
```bash
dotnet test TrainingApp.Tests                                   # everything automated
./scripts/run_all_checks.sh                                     # tests + coverage + all gates
python3 scripts/load_test.py --url http://localhost:5080/Account/Login --requests 200 --concurrency 10
```
