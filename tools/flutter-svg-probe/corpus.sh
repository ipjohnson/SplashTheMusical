#!/usr/bin/env bash
# Draws STM's attribute output of the corpus cases the files of cases/ name through flutter_svg with check.sh, and fails
# when flutter_svg discards an element of one. README.md describes the probe.
#
#   corpus.sh <attribute-svg-folder> [png-folder]
#   corpus.sh --write-list <attribute-svg-folder> <corpus-folder> [type...]
#
# The attribute-svg folder is the one mise run stm-attribute-svg writes, with a folder per type. cases/<type>.txt names
# the type's cases, one <type>/<case> per line. The first form copies each listed case's SVG to
# .artifacts/flutter-probe/corpus/svg as <type>__<case>.svg and draws the folder. The PNGs go to png-folder,
# .artifacts/flutter-probe/corpus/png by default. --write-list rewrites cases/<type>.txt with the first 20 accepted
# cases of the type, by name, that have an attribute output: for each type named, or for every type of the folder
# after removing the files of cases/. A mockup or figure case, which has no facts, is accepted when STM drew it.
set -euo pipefail

probe="$(cd "$(dirname "$0")" && pwd)"
repo="$(cd "$probe/../.." && pwd)"
cases="$probe/cases"
LC_COLLATE=C

if [ "${1:-}" = "--write-list" ]; then
	if [ $# -lt 3 ]; then
		echo "usage: corpus.sh --write-list <attribute-svg-folder> <corpus-folder> [type...]" >&2
		exit 2
	fi
	svgs="$2"
	corpus="$3"
	shift 3
	types=("$@")
	if [ ${#types[@]} -eq 0 ]; then
		rm -f "$cases"/*.txt
		for dir in "$svgs"/*/; do
			types+=("$(basename "$dir")")
		done
	fi
	mkdir -p "$cases"
	total=0
	files=0
	for type in "${types[@]}"; do
		list="$(find "$svgs/$type" -maxdepth 1 -name '*.svg' -exec basename {} .svg \; | LC_ALL=C sort | while read -r name; do
			if grep -qx "accept	yes" "$corpus/$type/$name.facts.txt" 2>/dev/null || [ -f "$corpus/$type/$name.mockup" ] || [ -f "$corpus/$type/$name.figure" ]; then
				echo "$type/$name"
			fi
		done | head -n 20 || true)"
		rm -f "$cases/$type.txt"
		if [ -n "$list" ]; then
			echo "$list" >"$cases/$type.txt"
			total=$((total + $(wc -l <"$cases/$type.txt")))
			files=$((files + 1))
		fi
	done
	echo "flutter-probe: wrote $total cases in $files files to $cases"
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
done < <(cat "$cases"/*.txt)
if [ "$missing" -ne 0 ]; then
	exit 1
fi

bash "$probe/check.sh" "$folder" "${2:-$repo/.artifacts/flutter-probe/corpus/png}"
