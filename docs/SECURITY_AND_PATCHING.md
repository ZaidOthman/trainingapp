# Runtime Security and Patch Management
NOS: TECDT510405 - Performance Criterion 4 (and the security checks of Criterion 3)

Runtime security controls and patch management are kept as **two separate, auditable activities**.

## Part A - Runtime security controls
| # | Control | Where | How to verify |
|---|---------|-------|---------------|
| S-1 | Container runs as non-root user | `Dockerfile` (`USER app`) | `docker compose exec app id` shows uid 1654 (`app`) |
| S-2 | All Linux capabilities dropped, no privilege escalation | `docker-compose.yml` (`cap_drop`, `no-new-privileges`) | `scripts/policy_check.py` rules DC-3, DC-4 |
| S-3 | Database not reachable from outside Docker | compose has no `ports:` on `db` | `scripts/policy_check.py` rule DC-2 |
| S-4 | No secret in Git: DB password comes from `.env` (generated) or from `appsettings.Development.json` (ignored by Git) | `.gitignore`, `scripts/setup_env.sh` | `git check-ignore -v .env TrainingApp/appsettings.Development.json` shows both files are ignored |
| S-5 | Browser protections: CSP, X-Frame-Options, X-Content-Type-Options, Referrer-Policy, Permissions-Policy | `Observability/SecurityHeaders.cs` | `curl -I http://localhost:5080/Account/Login`; tests `SecurityHeadersTests`, `IntegrationTests` |
| S-6 | Anti-forgery token on every POST, HttpOnly cookie, PBKDF2 password hashing, role checks on every page | existing (months 3-4) | `AuthServiceTests`, `PasswordServiceTests`, `IntegrationTests` |
| S-7 | Resource limits (memory, CPU) limit the damage of a runaway process | `docker-compose.yml` | `scripts/policy_check.py` rules DC-5, DC-6 |

**Finding fixed in release 1.1.0:** the SQL Server `sa` password was written in `appsettings.json`, which is committed to
source control. It now lives only in `appsettings.Development.json` (listed in `.gitignore`) and in `.env` for Docker.
Because the old value existed in earlier copies of the project, treat it as used up: it is a local demo password on one
laptop and must never be reused anywhere real.

## Part B - Patch management
**Process (weekly, and before every release):**
1. Run `./scripts/patch_check.sh` - lists vulnerable packages, outdated packages and the base images in use, and saves
   a dated report in `docs/patch-log/`.
2. Decide for each finding: **patch now** (security issue), **schedule** (normal update), or **accept** (with reason).
3. Apply the patch on a branch, push, and let CI run all quality gates.
4. Approve the release (approval control) and record it in the patch log below.
5. **Automation:** `.github/dependabot.yml` opens pull requests for NuGet, Docker and GitHub Actions updates every week.

**Patch log** (fill in only what you really did)
| Date | Finding | Source (report / Dependabot / Trivy) | Decision | Done on | Verified by |
|------|---------|--------------------------------------|----------|---------|-------------|
| | | | | | |

**Known platform issue:** .NET 8 reached end of support on 10 November 2026 (Microsoft announcement). No more security
fixes are published for it. The planned remedy is an upgrade to .NET 10 (LTS, supported to November 2028); see TD-01
in `docs/TECH_DEBT_REGISTER.md`.
