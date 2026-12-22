#!/usr/bin/env bash
set -euo pipefail

if ! pgrep -f '[u]nityhub' >/dev/null; then
  nohup unityhub --no-sandbox >"$HOME/unityhub.log" 2>&1 </dev/null &
fi
