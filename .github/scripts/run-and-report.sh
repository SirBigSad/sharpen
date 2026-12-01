#!/usr/bin/env bash
# Runs a command. If it fails, its error lines become a GitHub annotation and a job summary,
# so the failure can be read from the Checks page (or API) without digging through logs.
#
# Usage: run-and-report.sh "<title>" <command> [args...]
set -uo pipefail

title="$1"
shift

log="$(mktemp)"
"$@" 2>&1 | tee "$log"
status=${PIPESTATUS[0]}

if [ "$status" -ne 0 ]; then
  summary="$(grep -E "error|Error|Failed|failed|Assert|Exception|Expected|Actual|   at " "$log" \
    | grep -v -E "warning|0 Error\(s\)|Failed: 0" \
    | awk '!seen[$0]++' \
    | head -n 120)"
  if [ -z "$summary" ]; then
    summary="$(tail -n 80 "$log")"
  fi

  escaped="$(printf '%s' "$summary" | sed -e 's/%/%25/g' -e 's/\r//g' | awk 'BEGIN { ORS = "%0A" } { print }')"
  echo "::error title=${title}::${escaped}"

  {
    echo "### ${title} failed"
    echo '```'
    echo "$summary"
    echo '```'
  } >> "${GITHUB_STEP_SUMMARY:-/dev/null}"
fi

exit "$status"
