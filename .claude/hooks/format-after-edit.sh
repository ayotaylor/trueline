#!/usr/bin/env bash
# PostToolUse hook: format the file Claude just edited.
#   C# under api/  -> dotnet format (whitespace, style and analyzers, per .editorconfig)
#   TS under ui/   -> Prettier (ui/.prettierrc.json; ui/api/ is generated and skipped)
# A formatter failure is reported but never undoes the edit.
set -uo pipefail

root="${CLAUDE_PROJECT_DIR:-$(cd "$(dirname "$0")/../.." && pwd)}"
# Fallbacks for shells that don't load the user's profile (Homebrew node, dotnet).
export PATH="$PATH:/opt/homebrew/bin:/usr/local/bin:/usr/local/share/dotnet"

file="$(jq -r '.tool_input.file_path // empty')"
[[ -n "$file" && -f "$file" ]] || exit 0
rel="${file#"$root"/}"

case "$rel" in
  api/*.cs)
    if ! out="$(dotnet format "$root/api/Trueline.sln" --include "$rel" --verbosity quiet 2>&1)"; then
      echo "dotnet format failed for $rel: $out" >&2
      exit 1
    fi
    ;;
  ui/api/*) ;; # generated client: never hand-formatted
  ui/*.ts | ui/*.tsx)
    if ! out="$(cd "$root/ui" && ./node_modules/.bin/prettier --write --log-level warn "${rel#ui/}" 2>&1)"; then
      echo "prettier failed for $rel: $out" >&2
      exit 1
    fi
    ;;
esac
exit 0
