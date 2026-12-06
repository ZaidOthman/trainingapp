#!/usr/bin/env bash
# Controlled incident drill: stops the database on purpose, measures how fast it is DETECTED and how
# fast the service RECOVERS, runs the triage tool, and writes a report with a post-incident review
# to fill in. Everything measured is real; the review text is written by you.
#
#   ./scripts/incident_drill.sh                      # app started with "dotnet run", DB container sqlserver2
#   APP_URL=http://localhost:5081 DB_CONTAINER=trainingapp-db-1 ./scripts/incident_drill.sh   # compose stack
set -uo pipefail
cd "$(dirname "$0")/.."
APP_URL="${APP_URL:-http://localhost:5080}"
DB_CONTAINER="${DB_CONTAINER:-sqlserver2}"
STAMP=$(date -u '+%Y%m%d-%H%M%S')
REPORT="docs/incidents/DRILL-$STAMP.md"
TRIAGE_OUT=$(mktemp)

ready() { curl -s -o /dev/null -m 4 -w "%{http_code}" "$APP_URL/health/ready" 2>/dev/null || true; }
now() { date +%s; }

sudo -v
echo "Checking the app is healthy before the drill ..."
if [ "$(ready)" != "200" ]; then
  echo "The app is not ready at $APP_URL. Start it first (see Docker_and_Startup_Notes.md)."; exit 1
fi

echo ">>> INJECT: stopping $DB_CONTAINER"
T_INJECT=$(now); INJECT_ISO=$(date -u '+%H:%M:%S')
sudo docker stop "$DB_CONTAINER" >/dev/null

echo ">>> DETECT: polling $APP_URL/health/ready every second ..."
T_DETECT=""
for _ in $(seq 1 60); do
  if [ "$(ready)" != "200" ]; then T_DETECT=$(now); DETECT_ISO=$(date -u '+%H:%M:%S'); break; fi
  sleep 1
done
if [ -z "$T_DETECT" ]; then echo "Not detected within 60 s - starting the database again."; sudo docker start "$DB_CONTAINER" >/dev/null; exit 1; fi
echo "Detected after $((T_DETECT - T_INJECT)) s  (readiness now reports the failure)."

echo ">>> TRIAGE: running the automated triage tool"
APP_URL="$APP_URL" DB_CONTAINER="$DB_CONTAINER" ./scripts/triage.sh | tee "$TRIAGE_OUT"
echo
echo "TAKE YOUR SCREENSHOTS NOW (browser at $APP_URL/health/ready and this terminal)."
read -r -p "Press ENTER to start recovery ... " _

echo ">>> RECOVER: starting $DB_CONTAINER"
T_RESTART=$(now)
sudo docker start "$DB_CONTAINER" >/dev/null
T_RECOVER=""
for _ in $(seq 1 180); do
  if [ "$(ready)" = "200" ]; then T_RECOVER=$(now); RECOVER_ISO=$(date -u '+%H:%M:%S'); break; fi
  sleep 2
done
if [ -z "$T_RECOVER" ]; then echo "Did not recover within 6 minutes - investigate with ./scripts/triage.sh"; exit 1; fi

MTTD=$((T_DETECT - T_INJECT)); MTTR=$((T_RECOVER - T_INJECT)); RESTART_TO_READY=$((T_RECOVER - T_RESTART))
echo "Recovered. Time to detect: ${MTTD}s | Time to recover (from failure): ${MTTR}s | restart-to-ready: ${RESTART_TO_READY}s"

{
  echo "# Incident drill report - $STAMP (UTC)"
  echo
  echo "> This was a **planned drill**, not a production incident. The timeline numbers were measured by the script."
  echo
  echo "## 1. Summary"
  echo "| Item | Value |"
  echo "|------|-------|"
  echo "| Scenario | Database container stopped on purpose ($DB_CONTAINER) |"
  echo "| Severity (drill) | SEV-2 (service degraded: pages that need data fail) |"
  echo "| Failure injected | $INJECT_ISO UTC |"
  echo "| Detected by | /health/ready returned HTTP 503 at $DETECT_ISO UTC |"
  echo "| Service recovered | $RECOVER_ISO UTC |"
  echo "| Time to detect (MTTD) | ${MTTD} s |"
  echo "| Time to recover (MTTR) | ${MTTR} s (restart to ready: ${RESTART_TO_READY} s) |"
  echo
  echo "## 2. Timeline"
  echo "1. $INJECT_ISO - database container stopped (injected failure)."
  echo "2. $DETECT_ISO - readiness check failed (detection, ${MTTD} s after injection)."
  echo "3. Triage tool run (output below) - it pointed to runbook R-01."
  echo "4. Database container started again (procedure R-01 in docs/RUNBOOK.md)."
  echo "5. $RECOVER_ISO - readiness returned HTTP 200 (recovered)."
  echo
  echo "## 3. Triage tool output"
  echo '```'
  cat "$TRIAGE_OUT"
  echo '```'
  echo
  echo "## 4. Escalation and communication"
  echo "[Zaid: write who you would have informed and how, using the escalation path in docs/ONCALL.md. In a drill, say what you WOULD have done.]"
  echo
  echo "## 5. Post-incident review (write in your own words)"
  echo "* **What happened?** [fill in]"
  echo "* **Root cause:** [fill in - for a drill: the failure was injected, so describe the weakness it exposed, if any]"
  echo "* **What went well?** [fill in]"
  echo "* **What went badly or was slow?** [fill in - look at the MTTD and restart-to-ready numbers above]"
  echo "* **Action items** (owner and date): [fill in]"
} > "$REPORT"

rm -f "$TRIAGE_OUT"
echo "Report written to $REPORT - open it and complete sections 4 and 5."
