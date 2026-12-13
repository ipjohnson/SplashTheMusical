#!/usr/bin/env bash
# Draws a sheet per look of STM's own into .artifacts/look-sheets/sheets: mermaid.js's SVG of each diagram of
# LookSpread, STM's SVG in the look as Chromium draws it, and STM's attribute output as flutter_svg draws it. Needs
# flutter on PATH. It also writes <look>-classes.png, the picture of each look in the README and on the site.
#
#   look-sheets.sh
set -euo pipefail

repo="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$repo"
out=.artifacts/look-sheets
looks=.artifacts/stm/look
rm -rf "$out"
mkdir -p "$out/cases"

test -d tools/oracle/node_modules || npm ci --prefix tools/oracle --no-audit --no-fund
STM_LOOK_SVG_DIR="$repo/$looks" dotnet run --project tests/SplashTheMusical.Conformance -- --filter "FullyQualifiedName~SplashTheMusical.Conformance.LookSvgsTests."

# The diagrams of one look are the spread, and mermaid.js draws each once.
first=$(head -n 1 "$looks/looks.txt" | cut -f 1)
cp -R "$looks/corpus/$first/." "$out/cases/"
node tools/oracle/facts.mjs "$out/cases" "$out/facts" "$out/mermaid-svg"

while IFS=$'\t' read -r name background; do
	mkdir -p "$out/flutter/svg/$name"
	(cd "$looks/attribute-svg/$name" && find . -name '*.svg') | while read -r file; do
		file="${file#./}"
		cp "$looks/attribute-svg/$name/$file" "$out/flutter/svg/$name/${file//\//-}"
	done
	SVG_PROBE_BACKGROUND="$background" bash tools/flutter-svg-probe/check.sh "$out/flutter/svg/$name" "$out/flutter/png/$name"
done < "$looks/looks.txt"

node tools/oracle/look-sheets.mjs "$looks" "$out/mermaid-svg" "$out/flutter/png" "$out/sheets"
