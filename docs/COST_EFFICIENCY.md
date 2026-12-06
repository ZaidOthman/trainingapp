# Cost, Efficiency and Sustainability
NOS: TECDT510405 - Performance Criterion 10

Principle: measure first, then propose. No price is invented here; the numbers come from the scripts.

## 1. Metrics we track
| Metric | Why it matters | How measured |
|--------|----------------|--------------|
| Image size (MB) | disk, download time, attack surface | `scripts/compare_image_sizes.sh`, `docker images` |
| Memory use idle / under load | decides the memory limit (cost of the host) | `scripts/cost_report.sh` |
| CPU use idle / under load | decides the CPU limit; idle CPU = wasted energy | `scripts/cost_report.sh` |
| Requests per second at the SLO | capacity of one instance | `scripts/load_test.py` |
| CI run time | developer waiting time and runner minutes | GitHub Actions run page |

## 2. Measured results (fill in from your own runs)
| Metric | Value | Date | Evidence file |
|--------|-------|------|---------------|
| Image size, standard `aspnet:8.0` | [__ MB] | | `compare_image_sizes.sh` output |
| Image size, chiseled | [__ MB] | | same |
| App memory idle / under load | [__ / __ MiB] | | `docs/evidence/cost_report_*.md` |
| DB memory idle / under load | [__ / __ MiB] | | same |
| Requests per second (200 requests, 10 parallel) | [__] | | load test output |

## 3. Optimisation proposals (decide after measuring)
| # | Proposal | Expected benefit | Risk / cost | Decision |
|---|----------|------------------|-------------|----------|
| O-1 | Use the chiseled runtime image (`Dockerfile.chiseled`) | smaller image, fewer packages to patch | no shell, so the bash HEALTHCHECK must move to the orchestrator | [accept / reject after measuring] |
| O-2 | Lower the app memory limit if the measured peak is far below 512 MB | smaller host needed | out-of-memory restarts if set too low | [decide] |
| O-3 | Cache the dashboard numbers for a short time | fewer database queries | numbers may be a few seconds old | [decide] |
| O-4 | Stop the compose stack when not in use | saves laptop CPU, memory and energy | none | accept |
| O-5 | Cache NuGet packages in CI | shorter CI time = fewer runner minutes | cache must be invalidated on package changes | [decide] |

## 4. Sustainability notes
* Efficient code and small images reduce energy per request; right-sizing limits avoids paying for idle capacity.
* The load test and CI run only on pushes, not on a timer.
* Idle CPU of the stack is measured in the cost report, so waste is visible.
