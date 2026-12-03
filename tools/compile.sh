#!/bin/bash
# compile.sh <python source dir> <module system dir> <work dir>
# Compiles decompiled (or edited) module_*.py into <work dir>/out with the stock module system compiler.
# <module system dir> supplies header_*.py and process_*.py (not included here).
# <work dir>/src, <work dir>/out and <work dir>/logs are deleted and recreated.
# Runs Python 2.7 in podman without network. Set PYTHON2=/path/to/python2 to use a local one instead.
set -euo pipefail
[ $# -eq 3 ] || { sed -n '2,6s/^# //p' "$0" >&2; exit 2; }
here=$(dirname "$(realpath "$0")"); src=$(realpath "$1"); ms=$(realpath "$2"); mkdir -p "$3"; w=$(realpath "$3")
[ -f "$ms/process_init.py" ] || { echo "no process_init.py in $ms" >&2; exit 2; }
[ -f "$src/module_scripts.py" ] || { echo "no module_scripts.py in $src" >&2; exit 2; }
case "$src/" in "$w/src/"*|"$w/out/"*|"$w/logs/"*) echo "source dir is inside a directory that gets deleted" >&2; exit 2;; esac
case "$ms/" in "$w/src/"*|"$w/out/"*|"$w/logs/"*) echo "module system dir is inside a directory that gets deleted" >&2; exit 2;; esac
rm -rf "$w/src" "$w/out" "$w/logs"; mkdir "$w/src" "$w/out" "$w/logs"

cp "$ms"/{header,process}_*.py "$w/src/"; cp "$src"/*.py "$w/src/"
echo 'export_dir = "../out/"' > "$w/src/module_info.py"
# names the decompiler emits that the stock headers lack
(echo "from header_common import *"; cat "$here/header_compat.py") > "$w/src/header_compat.py"
for f in "$w"/src/module_*.py; do
  n=$(grep -nE "^from .* import \*" "$f" | tail -1 | cut -d: -f1 || true)
  [ -z "$n" ] || sed -i "${n}a from header_compat import *" "$f"
done
# keep the original global variable order (saves depend on it); new globals go at the end
if [ -f "$src/variables.txt" ]; then
  python3 -I -c "import sys; print('reserved_variables = ' + repr([l.strip() for l in open(sys.argv[1], encoding='latin-1') if l.strip()]))" "$src/variables.txt" > "$w/src/module_variables.py"
elif [ ! -f "$w/src/module_variables.py" ]; then echo 'reserved_variables = []' > "$w/src/module_variables.py"; fi

steps='fail=0
for p in init global_variables strings skills music animations meshes sounds skins map_icons factions items scenes troops particle_sys scene_props tableau_materials presentations party_tmps parties quests info_pages scripts mission_tmps game_menus simple_triggers dialogs global_variables_unused postfx; do
  ${PYTHON2:-python} -B process_$p.py > ../logs/$p 2>&1 || { echo "EXIT-FAIL $p"; fail=1; }
  grep -nE "Error|Warning|WARNING" ../logs/$p | sort | uniq -c | sort -rn | head -4 | sed "s/^/[$p] /"
done
exit $fail'
if [ -n "${PYTHON2:-}" ]; then cd "$w/src"; PYTHON2="$PYTHON2" sh -c "$steps"
else podman run --rm --network none --security-opt label=disable -v "$w":/w -w /w/src docker.io/library/python:2.7-slim sh -c "$steps"; fi
echo "compiled to $w/out"
