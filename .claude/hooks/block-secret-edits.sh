#!/usr/bin/env bash
# PreToolUse hook: refuse edits that would put secrets in the repo.
#   - .env and .env.* files (except the committed .env.example template)
#   - appsettings*.json edits that add a connection string or a secret-looking key
# Exit 2 blocks the tool call; stderr is shown to Claude as the reason.
# Only Claude's file-editing tools pass through here, not shell commands.
set -uo pipefail

input="$(cat)"
file="$(jq -r '.tool_input.file_path // empty' <<<"$input")"
[[ -n "$file" ]] || exit 0
name="$(basename "$file")"

case "$name" in
  .env.example) exit 0 ;;
  .env | .env.*)
    echo "Blocked: $name holds local secrets and is off limits to Claude. Edit it yourself, or change .env.example instead." >&2
    exit 2
    ;;
  appsettings*.json)
    # The text this edit would write: Write's content, Edit's new_string, or MultiEdit's edits.
    new_text="$(jq -r '[.tool_input.content, .tool_input.new_string, (.tool_input.edits // [] | .[].new_string)] | map(select(. != null)) | join("\n")' <<<"$input")"
    if grep -qiE '"ConnectionStrings"|"[^"]*(password|secret|apikey|api_key|token|privatekey)[^"]*"[[:space:]]*:' <<<"$new_text"; then
      echo "Blocked: this edit adds a connection string or secret to $name. Secrets come from user secrets locally (dotnet user-secrets) and environment variables elsewhere, never from appsettings files." >&2
      exit 2
    fi
    ;;
esac
exit 0
