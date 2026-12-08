#!/usr/bin/env bash
set -euo pipefail

suite=$1
project=$2
shift 2

# Use a new directory so an earlier run cannot satisfy this suite's check.
results_root="$PWD/TestResults/ci-linux"
mkdir -p "$results_root"
results_dir=$(mktemp -d "$results_root/$suite.XXXXXXXX")
trx_name="${suite}_results.trx"

dotnet test "$project" "$@" --results-directory "$results_dir" \
  --logger "trx;LogFileName=$trx_name" -- RunConfiguration.TreatNoTestsAsError=true

# VSTest can succeed when every discovered test is skipped.
python3 - "$results_dir/$trx_name" "$suite" <<'PY'
import sys
import xml.etree.ElementTree as ET

report_path, suite = sys.argv[1:]
namespace = {"trx": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
try:
    counters = ET.parse(report_path).find("trx:ResultSummary/trx:Counters", namespace)
    if counters is None:
        raise ValueError("TRX execution counters are missing")
    executed = int(counters.attrib["executed"])
except (OSError, ET.ParseError, KeyError, ValueError) as error:
    raise SystemExit(f"{suite}: cannot verify test execution from {report_path}: {error}")

if executed <= 0:
    raise SystemExit(f"{suite}: no tests executed ({report_path})")
print(f"{suite}: {executed} tests executed")
PY
