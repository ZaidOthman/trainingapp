#!/usr/bin/env bash
# Measures what the running docker compose stack costs in resources (disk, memory, CPU) and saves it.
# Run it while the stack is up:  docker compose up -d --build  ->  ./scripts/cost_report.sh
cd "$(dirname "$0")/.."
STAMP=$(date -u '+%Y%m%d-%H%M%S')
OUT="docs/evidence/cost_report_$STAMP.md"

if ! sudo docker compose ps --status running --quiet 2>/dev/null | grep -q .; then
  echo "The compose stack is not running. Start it first: docker compose up -d --build"; exit 1
fi

# one idle sample, then one sample while a small load runs
IDLE=$(sudo docker stats --no-stream --format '| {{.Name}} | {{.CPUPerc}} | {{.MemUsage}} | {{.MemPerc}} |')
python3 scripts/load_test.py --url http://localhost:5081/Account/Login --requests 300 --concurrency 10 > /dev/null 2>&1 &
LOADPID=$!
sleep 2
LOADED=$(sudo docker stats --no-stream --format '| {{.Name}} | {{.CPUPerc}} | {{.MemUsage}} | {{.MemPerc}} |')
wait $LOADPID 2>/dev/null

{
  echo "# Resource and cost report - $STAMP (UTC)"
  echo
  echo "## Image sizes"
  echo '```'
  sudo docker images --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E 'trainingapp|mssql' || true
  echo '```'
  echo
  echo "## Idle"
  echo "| Container | CPU | Memory | Memory % of limit |"
  echo "|-----------|-----|--------|-------------------|"
  echo "$IDLE"
  echo
  echo "## Under load (300 requests, 10 at a time)"
  echo "| Container | CPU | Memory | Memory % of limit |"
  echo "|-----------|-----|--------|-------------------|"
  echo "$LOADED"
  echo
  echo "## Disk used by Docker"
  echo '```'
  sudo docker system df
  echo '```'
  echo
  echo "## Interpretation (write it yourself)"
  echo "* Is the memory limit too high or too low for the measured use? [fill in]"
  echo "* Which resource would you reduce first, and what is the risk? [fill in]"
} | tee "$OUT"
echo
echo "Saved to $OUT"
