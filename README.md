# warband-decomp

Command-line decompiler for Mount & Blade: Warband modules. It converts a module's compiled `.txt` files into module system `.py` files, and the included scripts compile them back.

Fork of [cuellius/decomp](https://github.com/cuellius/decomp). The Windows GUI and the shader (`.fx`/`.fxo`) decompiler, which needed Windows APIs, are removed.

**IMPORTANT:** this program is for your own use, to develop a mod for yourself. Publishing work that uses someone else's code obtained with it counts as using their resources without consent, with all the consequences.

## Build

Needs the .NET 8 SDK:

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o dist
```

Without the SDK, through podman:

```bash
podman run --rm --security-opt label=disable -v "$PWD":/s -w /s mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o dist
```

The result is `dist/decomp`, which runs without .NET installed.

## Decompile

```bash
dist/decomp <module dir> <out dir> [mode]
dist/decomp <file> <out dir> [mode]
```

| Mode | Game |
|---|---|
| 0 | M&B 1.011 / 1.010 |
| 1 | Warband 1.153 + WSE |
| 2 (default) | Warband 1.17x + WSE |
| 3 | Caribbean |

Only mode 2 has been tested in this fork. Single-file mode also accepts WSE2's `core_shaders.brf` and `core_physics_materials.brf` (untested).

## Compile

```bash
tools/compile.sh <python source dir> <module system dir> <work dir>
```

Output goes to `<work dir>/out`, and per-step logs to `<work dir>/logs`. `src`, `out` and `logs` inside the work dir are deleted on each run.

- `<module system dir>` must contain the `header_*.py` and `process_*.py` files of a Warband module system. They are not included here.
- Python 2.7 runs in a podman container without network access. Set `PYTHON2=/path/to/python2` to use a local one.
- `variables.txt` in the source dir fixes the order of global variables, which existing saves depend on. New globals go at the end.
- `map.txt`, `module.ini`, `game_variables.txt` and `Data/` are not compiled. Use the module's originals.

## Round trip

```bash
tools/roundtrip.sh <module dir> <module system dir> <work dir> [mode]
```

Decompiles, recompiles and compares with the original using `tools/cmp.py`, which ignores whitespace and float formatting. `variable_uses.txt` always differs and is not counted, because it only holds compiler usage counts. Prophesy of Pendor 3.9.5 round-trips with no other differences.

A `NameError` in a log usually means the headers lack a name the decompiler emits. Add it to `tools/header_compat.py`.

## Text encoding

Files are read and written as Latin-1, so every byte survives, including modules that mix UTF-8 and Windows-1252. Edit the decompiled files as Latin-1 too.

## License

GPL-3.0, see [LICENSE](LICENSE).
