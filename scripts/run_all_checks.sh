#!/usr/bin/env bash
# One command that runs every local quality gate and prints a summary (take your screenshot of it).
# Run from the project root:   ./scripts/run_all_checks.sh
cd "$(dirname "$0")/.."
export PATH="$PATH:$HOME/.dotnet/tools"
LOG="docs/evidence/run_all_checks_$(date -u '+%Y%m%d-%H%M%S').log"
declare -a NAMES RESULTS

run() {
  local name="$1"; shift
  echo; echo "################  $name  ################"
  if "$@"; then RESULTS+=("PASS"); else RESULTS+=("FAIL"); fi
  NAMES+=("$name")
}

{
  rm -rf TestResults
  run "Build (Release)"        dotnet build TrainingApp.Tests/TrainingApp.Tests.csproj -c Release
  run "Tests + coverage"       dotnet test TrainingApp.Tests/TrainingApp.Tests.csproj -c Release --no-build --collect:"XPlat Code Coverage" --settings coverage.runsettings --results-directory TestResults
  run "Coverage gate"          python3 scripts/coverage_gate.py
  run "Vulnerable packages"    bash scripts/check_vulnerable_packages.sh
  run "Policy check"           python3 scripts/policy_check.py

  echo; echo "================ SUMMARY ================"
  for i in "${!NAMES[@]}"; do printf '%-24s %s\n' "${NAMES[$i]}" "${RESULTS[$i]}"; done
} 2>&1 | tee "$LOG"
echo "Log saved to $LOG"
