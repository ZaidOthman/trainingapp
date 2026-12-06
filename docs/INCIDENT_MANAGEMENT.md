# Incident Management
NOS: TECDT510405 - Performance Criterion 7

## 1. Process
```
Detect -> Triage -> Escalate / Communicate -> Fix -> Verify -> Post-incident review
```
| Step | What happens | Tool |
|------|--------------|------|
| Detect | Health check fails, SLO broken, or a user reports a problem | `/health/ready`, `/metrics`, Docker HEALTHCHECK |
| Triage | Collect facts, set severity, find the likely cause | `./scripts/triage.sh` (approved automated support tool) |
| Escalate | Follow the path in `docs/ONCALL.md` when the time limit for the level is reached | message to mentors |
| Communicate | Who / what / impact / next update | short message template below |
| Fix | Follow the runbook procedure the triage tool points to | `docs/RUNBOOK.md` |
| Verify | Health endpoints return 200, one sign-in works, `/metrics` shows the SLOs met | curl |
| Review | Blameless post-incident review within 2 working days | `docs/incidents/` |

## 2. Approved automated support tooling
Only these tools are approved for incident work, because they only **read** information or perform a documented step:
* `scripts/triage.sh` - read-only facts collection and likely-cause hint (no changes).
* `scripts/incident_drill.sh` - planned drill (stops the database on purpose) and report writer; only for drills.
* `scripts/load_test.py` - generates test traffic; never against a system that real users depend on.

## 3. Communication message template
```
[SEV-x] <short title>  - <time UTC>
Impact: <who/what cannot work>
Status: investigating / fixing / monitoring / resolved
Next update at: <time>
```

## 4. Drill procedure (how the evidence for this NOS is produced)
1. Make sure the app and its database are running and healthy.
2. Run `./scripts/incident_drill.sh` (mode B: `APP_URL=http://localhost:5081 DB_CONTAINER=trainingapp-db-1 ./scripts/incident_drill.sh`).
3. The script stops the database, measures the time to detect, runs triage, waits for you to take screenshots,
   restarts the database, measures the recovery time, and writes `docs/incidents/DRILL-<date>.md`.
4. Complete sections 4 and 5 of that file in your own words (escalation and post-incident review).
5. Create the action items in the post-incident review as real entries in `docs/TECH_DEBT_REGISTER.md` or `docs/CHANGE_CONTROL.md`.

## 5. Post-incident review rules
* Blameless: describe what the system and process allowed, not who made a mistake.
* Facts first (timeline from the report), then causes, then actions with an owner and a date.
* Only real events are recorded. A drill is labelled a drill.
