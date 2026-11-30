#!/usr/bin/env bash
# Draws STM's attribute output of the corpus cases cases.txt names through flutter_svg with check.sh, and fails when
# flutter_svg discards an element of one. README.md describes the probe.
#
#   corpus.sh <attribute-svg-folder> [png-folder]
#   corpus.sh --write-list <attribute-svg-folder> <corpus-folder>
#
# The attribute-svg folder is the one mise run stm-attribute-svg writes, with a folder per type. The first form copies
# each listed case's SVG to .artifacts/flutter-probe/corpus/svg as <type>__<case>.svg and draws the folder. The PNGs go
# to png-folder, .artifacts/flutter-probe/corpus/png by default. --write-list rewrites cases.txt with the first 20
# accepted cases of each type, by name, that have an attribute output.
set -euo pipefail

probe="$(cd "$(dirname "$0")" && pwd)"
repo="$(cd "$probe/../.." && pwd)"
list="$probe/cases.txt"

if [ "${1:-}" = "--write-list" ]; then
	if [ $# -ne 3 ]; then
		echo "usage: corpus.sh --write-list <attribute-svg-folder> <corpus-folder>" >&2
		exit 2
	fi
	svgs="$2"
	corpus="$3"
	{
		echo "# The accepted corpus cases whose attribute output corpus.sh draws through flutter_svg: the first 20 of each type"
		echo "# STM draws, by name. Rewrite it with: tools/flutter-svg-probe/corpus.sh --write-list <attribute-svg-folder> corpus"
		for dir in "$svgs"/*/; do
			type="$(basename "$dir")"
			find "$dir" -maxdepth 1 -name '*.svg' -exec basename {} .svg \; | LC_ALL=C sort | while read -r name; do
				if grep -qx "accept	yes" "$corpus/$type/$name.facts.txt" 2>/dev/null; then
					echo "$type/$name"
				fi
			done | head -n 20 || true
		done
	} >"$list"
	echo "flutter-probe: wrote $(grep -vc '^#' "$list") cases to $list"
	exit 0
fi

if [ $# -lt 1 ] || [ $# -gt 2 ]; then
	echo "usage: corpus.sh <attribute-svg-folder> [png-folder]" >&2
	exit 2
fi

svgs="$1"
folder="$repo/.artifacts/flutter-probe/corpus/svg"
rm -rf "$folder"
mkdir -p "$folder"
missing=0
while read -r name; do
	case "$name" in '#'* | '') continue ;; esac
	if [ ! -f "$svgs/$name.svg" ]; then
		echo "flutter-probe: $svgs/$name.svg is missing" >&2
		missing=1
		continue
	fi
	cp "$svgs/$name.svg" "$folder/${name//\//__}.svg"
done <"$list"
if [ "$missing" -ne 0 ]; then
	exit 1
fi

bash "$probe/check.sh" "$folder" "${2:-$repo/.artifacts/flutter-probe/corpus/png}"
