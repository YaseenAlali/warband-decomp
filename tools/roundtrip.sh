#!/bin/bash
# roundtrip.sh <module dir> <module system dir> <work dir> [mode]
# Decompiles a module to <work dir>/dec, recompiles it to <work dir>/out and compares the result with the original.
# DECOMP=/path/to/decomp overrides the default dist/decomp.
set -euo pipefail
[ $# -ge 3 ] || { sed -n '2,4s/^# //p' "$0" >&2; exit 2; }
here=$(dirname "$(realpath "$0")")
"${DECOMP:-$here/../dist/decomp}" "$1" "$3/dec" "${4:-2}"
"$here/compile.sh" "$3/dec" "$2" "$3"
python3 -I "$here/cmp.py" "$1" "$3/out"
