# On-call Procedure
NOS: TECDT510405 - Performance Criterion 6

> This is a training application. The procedure below is the one **proposed** for it; names in the escalation path
> must be confirmed with the mentors before they are treated as agreed.

## 1. Severity levels
| Level | Meaning | Example | Acknowledge within | Target to restore |
|-------|---------|---------|--------------------|-------------------|
| SEV-1 | Nobody can use the app | app container down, all pages 5xx | 15 min | 1 hour |
| SEV-2 | Service degraded | database down (pages needing data fail), SLO broken | 30 min | 4 hours |
| SEV-3 | Minor problem, workaround exists | one page slow, cosmetic error | next working day | 3 working days |
(Times are proposed targets, not measured results.)

## 2. Rota (template)
| Week | Primary | Backup |
|------|---------|--------|
| [dates] | Zaid Othman | [name - to be agreed] |

Working pattern of the intern: 5 days per week, 6 hours per day. Outside those hours no support is provided unless the
mentors agree otherwise.

## 3. Escalation path (proposed)
1. **Level 1 - Primary on-call:** Zaid Othman - runs `./scripts/triage.sh`, follows `docs/RUNBOOK.md`.
2. **Level 2 - Apprenticeship mentor:** Eng. Osaid Ghunmat - if not solved in 30 minutes or SEV-1.
3. **Level 3 - Industry mentor:** Eng. Mohmmad Alfayez - SEV-1 not solved in 1 hour, data loss, or a security problem.

## 4. What the on-call person does
1. **Acknowledge** the alert and note the time.
2. **Triage:** `./scripts/triage.sh`; classify the severity.
3. **Communicate:** short message to the mentors (what is broken, impact, next update time). Update every 30 minutes for SEV-1.
4. **Fix** using the runbook procedure; if a fix needs a change, record it in `docs/CHANGE_CONTROL.md`.
5. **Close:** confirm health endpoints, tell the mentors, and write the post-incident review (`docs/INCIDENT_MANAGEMENT.md`).

## 5. Handover checklist (end of each on-call week)
* Open incidents and their status.
* Changes made to the system this week.
* Anything fragile the next person must know (for example "database container was restarted twice").
