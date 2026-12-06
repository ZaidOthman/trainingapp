# Change Control
NOS: TECDT510405 - Performance Criterion 9

## 1. Rules
1. Every change is made on a branch and merged through a pull request (or a push to `main` for a solo training project,
   with the CI result as the check).
2. A change is releasable only when all quality gates pass (`docs/CI_CD_AND_DEPLOYMENT.md`).
3. Documentation that describes the change is updated **in the same commit** (README, RUNBOOK, ARCHITECTURE, `openapi.json`).
4. Releases need an approval in the `production` environment.
5. Every release gets a version number and an entry in `docs/RELEASE_NOTES.md`.

## 2. Change record template (copy one row per change)
| ID | Date | Change | Reason | Risk | Tested by | Rollback | Approved by |
|----|------|--------|--------|------|-----------|----------|-------------|
| CH-001 | | | | | | | |

## 3. Records
| ID | Date | Change | Reason | Risk | Tested by | Rollback | Approved by |
|----|------|--------|--------|------|-----------|----------|-------------|
| CH-001 | [date] | Release 1.1.0: health/metrics endpoints, security headers, Docker + compose, CI pipeline, new tests, docs | NOS TECDT510405 work | Medium: new middleware runs on every request | all tests + CI + load test | previous image tag (RUNBOOK R-05) | [name] |

## 4. Documentation standards
* Markdown files in `docs/`, one topic per file, a title line with the related NOS and criterion.
* Tables for facts, short numbered lists for procedures, commands in code blocks.
* Placeholders `[fill in]` mean the information must be added by a person before submission.
