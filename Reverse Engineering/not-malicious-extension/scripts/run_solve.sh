#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
EXTRACT="$ROOT/challenge_files/extract2"

if [[ ! -f "$EXTRACT/libpython3.11.so.1.0" ]]; then
  echo "Missing challenge runtime at: $EXTRACT/libpython3.11.so.1.0" >&2
  exit 1
fi

gcc -O2 -o "$ROOT/scripts/py311_eval" "$ROOT/scripts/py311_eval.c" \
  -L"$EXTRACT" -lpython3.11 -Wl,-rpath,"$EXTRACT"

PYTHONHOME="$EXTRACT" \
PYTHONPATH="$ROOT/scripts/py311mods:$EXTRACT/base_library.zip:$EXTRACT/python3.11:$EXTRACT" \
"$ROOT/scripts/py311_eval" \
  "import sys; sys.path.insert(0, r'$EXTRACT')" \
  "exec(open(r'$ROOT/scripts/solve_ctf2.py').read())"
