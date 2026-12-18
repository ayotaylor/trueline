#!/usr/bin/env bash
# Fails if any slice spec (docs/slices/NN-*.md) lacks a "## Tasks" section
# with at least one numbered task in the form "- [ ] **N.M" or "- [x] **N.M",
# or if any task number doesn't match the slice number in the file name.
set -euo pipefail

status=0
shopt -s nullglob
for file in docs/slices/[0-9][0-9]-*.md; do
  slice=$((10#$(basename "$file" | cut -c1-2)))

  if ! grep -q '^## Tasks' "$file"; then
    echo "ERROR: $file has no '## Tasks' section"
    status=1
    continue
  fi

  tasks=$(grep -Eo '^- \[[ xX]\] \*\*[0-9]+\.[0-9]+[a-z]?' "$file" || true)
  if [ -z "$tasks" ]; then
    echo "ERROR: $file has no numbered tasks (expected '- [ ] **${slice}.1 ...')"
    status=1
    continue
  fi

  while read -r line; do
    number=$(echo "$line" | grep -Eo '[0-9]+\.[0-9]+[a-z]?')
    if [ "${number%%.*}" != "$slice" ]; then
      echo "ERROR: $file task $number doesn't belong to slice $slice"
      status=1
    fi
  done <<< "$tasks"
done

[ $status -eq 0 ] && echo "Slice specs OK"
exit $status
