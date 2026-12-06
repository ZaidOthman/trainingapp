#!/usr/bin/env python3
"""Quality gate: fail when line coverage is lower than the minimum.
Usage: python3 scripts/coverage_gate.py [minimum_percent]   (default: env COVERAGE_MIN or 40)"""
import glob
import os
import sys
import xml.etree.ElementTree as ET

minimum = float(sys.argv[1]) if len(sys.argv) > 1 else float(os.environ.get("COVERAGE_MIN", "40"))
files = glob.glob("TestResults/**/coverage.cobertura.xml", recursive=True)
if not files:
    print("FAIL: no coverage file found under TestResults/. Run the tests with --collect:\"XPlat Code Coverage\" first.")
    sys.exit(1)

newest = max(files, key=os.path.getmtime)
root = ET.parse(newest).getroot()
percent = float(root.attrib["line-rate"]) * 100
print(f"Coverage file : {newest}")
print(f"Line coverage : {percent:.1f}%   (minimum required: {minimum:.0f}%)")

if percent < minimum:
    print("FAIL: coverage is below the quality gate.")
    sys.exit(1)
print("PASS: coverage gate")
