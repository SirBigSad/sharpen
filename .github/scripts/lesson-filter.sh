#!/usr/bin/env bash
# Prints the SHARPEN_LESSONS filter for a push: the lesson-id prefixes of the units whose lesson
# files changed (for example "1.2.,1.3."), or nothing, which means "test every lesson".
# Anything other than lesson files changing (engine, app, tests, CI) always tests everything.
#
# Usage: lesson-filter.sh <before-sha> <after-sha>
set -euo pipefail

before="${1:-}"
after="${2:-HEAD}"

if [[ -z "$before" || "$before" =~ ^0+$ ]] || ! git cat-file -e "${before}^{commit}" 2>/dev/null; then
  exit 0
fi

changed="$(git diff --name-only "$before" "$after")"
if [[ -z "$changed" ]]; then
  exit 0
fi

prefixes=()
while IFS= read -r file; do
  case "$file" in
    src/Sharpen.Core/Learning/Content/Unit_*.cs)
      unit="$(basename "$file" .cs)"
      unit="${unit#Unit_}"
      prefixes+=("${unit//_/.}.")
      ;;
    src/Sharpen.Core/Learning/Content/CourseContent.cs | docs/* | *.md)
      ;;
    *)
      exit 0
      ;;
  esac
done <<< "$changed"

(IFS=,; echo "${prefixes[*]:-}")
