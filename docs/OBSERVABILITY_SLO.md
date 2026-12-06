# Observability, SLIs and SLOs
NOS: TECDT510405 - Performance Criterion 5

## 1. The three signals
| Signal | What the app provides | How to see it |
|--------|-----------------------|---------------|
| **Logs** | Standard .NET logs. In Docker they are written as JSON lines (`Logging__Format=json`) so tools can parse them. Failed logins, sign-ins and database errors are already logged by the code. | `docker compose logs app` / terminal of `dotnet run` |
| **Metrics** | `RequestMetrics` counts every request, every HTTP 5xx and keeps the last 1000 latencies | `GET /metrics` |
| **Health** | `/health/live` (process alive), `/health/ready` (database reachable, 503 when not) | browser or `curl` |
| Traces | Not implemented (single service). Recorded as future work. | - |

## 2. SLIs (what we measure)
| SLI | Definition | Source |
|-----|------------|--------|
| Availability | requests that did NOT end in HTTP 5xx / all requests | `/metrics` -> `availabilityPercent` |
| Latency | 95th percentile of request duration of the last 1000 requests | `/metrics` -> `p95LatencyMs` |

## 3. SLOs (what we promise)
| SLO | Target | Why this number |
|-----|--------|-----------------|
| Availability | **99.5 %** of requests succeed | an internal training application; 99.5 % allows about 3.6 hours of failure per month |
| Latency | **p95 under 500 ms** | pages should feel instant; the smoke test already shows far lower values on a laptop |

The targets are constants in `Common/AppConstants.cs` and are printed by `/metrics` next to `availabilityMet` / `latencyMet`.

## 4. Error budget and how it is used in decisions
Error budget = 100 % - 99.5 % = **0.5 % of requests** may fail. Decision rule:
* Budget not used up -> releases continue normally.
* Budget used up (SLO broken in `/metrics` or in the CI load test) -> new features stop; fix reliability first.

## 5. Measuring the SLOs
```bash
curl -s http://localhost:5080/metrics
python3 scripts/load_test.py --url http://localhost:5080/Account/Login --requests 200 --concurrency 10
```
The load test exits with an error when an SLO is broken, so CI uses it as a quality gate.

## 6. Limits (honest list)
* Metrics live in memory: they restart from zero when the app restarts and are per instance.
* The numbers on a laptop are not production numbers.
* `/metrics` has no sign-in (it shows no personal data); put it behind the network firewall before real use.
