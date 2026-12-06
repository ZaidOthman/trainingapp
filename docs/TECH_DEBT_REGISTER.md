# Technical Debt and Dependency Register
NOS: TECDT510405 - Performance Criterion 8

Priority score = Impact (1-5) x Likelihood (1-5). 15 and above = fix in the next release; 8-14 = schedule; below 8 = accept or watch.
The signals come from `./scripts/tech_debt_report.sh` (outdated and vulnerable packages, markers, inline styles) and from the
known limitations written in `docs/RELEASE_NOTES.md`.

## 1. Register
| ID | Item | Type | Impact | Likelihood | Score | Decision | Status |
|----|------|------|-------:|-----------:|------:|----------|--------|
| TD-01 | The app targets **.NET 8**, which reached end of support on 10 Nov 2026 (no more security fixes). Docker base images `dotnet/sdk:8.0` and `aspnet:8.0` are affected too. | Dependency / lifecycle | 5 | 4 | **20** | Upgrade to .NET 10 LTS (change `TargetFramework`, EF Core `10.*`, Docker tags); CI is the safety net | Open - planned |
| TD-02 | Database `sa` password was committed in `appsettings.json` | Security debt | 4 | 5 | **20** | Moved to `appsettings.Development.json` (ignored by Git) and `.env` | **Resolved in 1.1.0** |
| TD-03 | Demo users with known passwords are seeded in every environment, also in the container (Production mode) | Security debt | 4 | 3 | **12** | Seed demo users only when a setting allows it; do not expose the container publicly | Open |
| TD-04 | A disabled user who is already signed in stays signed in until the cookie expires (30 min) | Functional debt (known limitation) | 3 | 3 | **9** | Check `IsActive` on each request or shorten the cookie | Open |
| TD-05 | Views use `style="..."` attributes, so the Content Security Policy needs `style-src 'unsafe-inline'` | Quality / security debt | 2 | 3 | **6** | Move inline styles into `site.css`, then remove `'unsafe-inline'` | Open - watch |
| TD-06 | SQL Server image tag `2022-latest` is not pinned to a specific update | Dependency | 3 | 3 | **9** | Pin to a tested cumulative update tag or digest | Open |
| TD-07 | Coverage gate set to 40 % without measuring first | Process debt | 2 | 3 | **6** | Run the coverage report, then set the gate a little below the real value and raise it step by step | Open |
| TD-08 | Integration tests use the in-memory provider, which ignores SQL constraints and unique indexes | Test debt | 3 | 3 | **9** | Add tests against a real SQL Server container (Testcontainers) | Open |
| TD-09 | Metrics live in memory (reset on restart, per instance); no traces | Observability debt | 2 | 3 | **6** | Export to a monitoring system when the app has more than one instance | Open - watch |
| TD-10 | No password reset, no two-factor sign-in, no client-side validation scripts | Functional debt (known limitation) | 3 | 2 | **6** | Backlog | Open - watch |

(Scores are my own proposal for the discussion with the mentor; change them if the mentor sees it differently.)

## 2. Dependency inventory
| Dependency | Version rule in the project | Purpose | Lifecycle note |
|------------|-----------------------------|---------|----------------|
| .NET / ASP.NET Core | `net8.0` | framework | **end of support 10 Nov 2026** (TD-01) |
| Microsoft.EntityFrameworkCore.SqlServer / .Design | `8.0.*` | database access | follows .NET 8 |
| Microsoft.EntityFrameworkCore.InMemory | `8.0.*` (tests) | fast test database | follows .NET 8 |
| Microsoft.AspNetCore.Mvc.Testing | `8.0.*` (tests) | integration tests | follows .NET 8 |
| xunit, Microsoft.NET.Test.Sdk, coverlet.collector | `2.*`, `17.*`, `6.*` (tests) | test tools | check weekly |
| Bootstrap (CDN) | 5.3.3 | page styling | loaded from a CDN, so also covered by the CSP |
| SQL Server image | `2022-latest` | database | TD-06 |

Latest real findings from the scripts (paste the summary lines here after running `scripts/tech_debt_report.sh`):
* Outdated packages: [fill in]
* Vulnerable packages: [fill in]
* Inline styles counted: [fill in]

## 3. Remediation plan (order of work)
1. TD-01 upgrade to .NET 10 (largest risk, mostly mechanical: project files, Docker tags, CI `dotnet-version`).
2. TD-03 and TD-04 (security behaviour).
3. TD-08 real-database tests, then TD-07 raise the coverage gate.
4. TD-05 move inline styles, then tighten the CSP.
