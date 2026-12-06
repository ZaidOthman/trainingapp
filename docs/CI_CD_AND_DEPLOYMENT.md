# CI/CD and Deployment
NOS: TECDT510405 - Performance Criteria 2 (CI/CD with quality gates) and 3 (containers and Infrastructure as Code)

## 1. Pipeline overview (`.github/workflows/ci.yml`)
```
push / pull request
   |
   +--> build-and-test      build, all tests, coverage gate             (quality gate 1)
   +--> security-gates      vulnerable packages, policy check, Hadolint (quality gate 2)
            |
            v
      container-scan-and-smoke   build image, Trivy scan, docker compose up,
                                 health checks, load test with SLO gate (quality gate 3)
            |
            v   (only on main, only after a HUMAN APPROVES)
          release   build image and push it to ghcr.io                  (approval control)
```

## 2. Quality gates
| Gate | Stops the pipeline when | Script / tool |
|------|-------------------------|---------------|
| Tests | any test fails | `dotnet test` |
| Coverage | line coverage < `COVERAGE_MIN` | `scripts/coverage_gate.py` |
| Packages | a NuGet package has a known vulnerability | `scripts/check_vulnerable_packages.sh` |
| Policy | a deployment rule is broken (root user, `:latest`, password in file, no limits, ...) | `scripts/policy_check.py` |
| Dockerfile lint | Hadolint reports an error | Hadolint |
| Image scan | a CRITICAL vulnerability with a fix exists | Trivy (pinned version) |
| SLO | availability < 99.5 % or p95 > 500 ms under load | `scripts/load_test.py` |

## 3. Approval control
The `release` job uses `environment: production`. In GitHub, the environment is configured with **Required reviewers**
(Settings -> Environments -> production). The job then pauses and waits until a reviewer presses **Approve**.
Setup steps are in `docs/GITHUB_SETUP.md`. Note: on GitHub's free plan this setting is available for **public**
repositories only.

## 4. Containers and Infrastructure as Code
| File | Role |
|------|------|
| `Dockerfile` | Multi-stage build; final image runs as non-root user `app`; HEALTHCHECK on `/health/live` |
| `docker-compose.yml` | The whole stack (app + SQL Server) described as code; passwords from `.env`; DB port not published; CPU and memory limits; `cap_drop: ALL`; `no-new-privileges` |
| `.env.example`, `scripts/setup_env.sh` | The secret is generated per machine, never stored in Git |
| `Dockerfile.chiseled` | Efficiency experiment (smaller image) - see `docs/COST_EFFICIENCY.md` |

Compose is the Infrastructure as Code for this project: the same file always builds the same environment
(`docker compose up -d --build`).

## 5. Deployment strategy, rollback and promotion
* **Environments:** developer laptop (`dotnet run`, port 5080) -> compose stack (port 5081, Production mode) -> image in `ghcr.io`.
* **Promotion:** the image is built once in CI; the approved image tagged with the commit hash is the one that is promoted.
* **Rollback:** every release image is tagged with its commit hash. To roll back, run the previous tag:
  `docker run ... ghcr.io/<owner>/trainingapp:<previous-commit-hash>` (procedure R-05 in `docs/RUNBOOK.md`).
* **Rollout:** all-at-once (single instance). A phased rollout needs more than one instance; recorded as future work.

## 6. Run the stack locally
```bash
./scripts/setup_env.sh
docker compose up -d --build
docker compose ps                 # db and app should be "healthy"
# open http://localhost:5081
docker compose down               # stop (add -v to delete the database volume)
```
