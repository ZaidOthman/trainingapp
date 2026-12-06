#!/usr/bin/env bash
# OPTIONAL external accessibility scan (WCAG 2 AA) of the login page with the "pa11y" tool.
# Needs Node.js (sudo apt-get install -y nodejs npm) and downloads a browser the first time (~150 MB).
# The automated tests in AccessibilityTests.cs already run without it.
URL="${1:-http://localhost:5080/Account/Login}"
if ! command -v npx >/dev/null 2>&1; then
  echo "Node.js (npx) is not installed - skipping the optional scan."; exit 0
fi
npx --yes pa11y@8 --standard WCAG2AA "$URL"
