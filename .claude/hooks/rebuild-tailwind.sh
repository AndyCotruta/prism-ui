#!/bin/bash
# PostToolUse hook: Rebuild Tailwind CSS when input.css is edited
# Receives tool call JSON on stdin

INPUT=$(cat)
FILE_PATH=$(echo "$INPUT" | jq -r '.tool_input.file_path // empty')

# Only trigger for the Tailwind input file
if [[ "$FILE_PATH" == *"input.css"* ]]; then
  cd "$CLAUDE_PROJECT_DIR"
  npx @tailwindcss/cli \
    -i packages/blazor/src/Prism.Blazor/wwwroot/css/tailwind/input.css \
    -o packages/blazor/src/Prism.Blazor/wwwroot/css/tailwind/output.css \
    --minify 2>/dev/null

  echo '{"hookSpecificOutput":{"hookEventName":"PostToolUse","additionalContext":"Tailwind CSS rebuilt successfully."}}'
fi
