#!/usr/bin/env bash
# Copies what the example app draws and is not committed into viewers/flutter/example: the first corpus case of each
# file of tools/flutter-svg-probe/cases, one per diagram type STM draws, to assets/generated/cases as
# <type>__<case>.<extension>, the animated flowchart of the animation fixtures to assets/generated/animated.mmd, and the
# four Liberation Sans faces and the four Liberation Mono faces of tools/oracle/fonts with their licence to fonts.
#
#   viewers/flutter/tool/prepare-example.sh
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
repo="$(cd "$here/../.." && pwd)"
example="$here/example"

rm -rf "$example/assets/generated" "$example/fonts"
mkdir -p "$example/assets/generated/cases" "$example/fonts"

count=0
for list in "$repo"/tools/flutter-svg-probe/cases/*.txt; do
	name="$(grep -v '^#' "$list" | grep -m 1 . || true)"
	[ -n "$name" ] || continue
	found=""
	for extension in mmd mockup; do
		if [ -f "$repo/corpus/$name.$extension" ]; then
			found="$repo/corpus/$name.$extension"
			cp "$found" "$example/assets/generated/cases/${name//\//__}.$extension"
			count=$((count + 1))
			break
		fi
	done
	if [ -z "$found" ]; then
		echo "prepare-example: corpus/$name has no .mmd or .mockup file" >&2
		exit 1
	fi
done

cp "$repo/tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd" "$example/assets/generated/animated.mmd"
for face in Regular Bold Italic BoldItalic; do
	cp "$repo/tools/oracle/fonts/LiberationSans-$face.ttf" "$repo/tools/oracle/fonts/LiberationMono-$face.ttf" "$example/fonts/"
done
cp "$repo/tools/oracle/fonts/LICENSE" "$example/fonts/LICENSE"
echo "prepare-example: copied $count corpus cases, the animated flowchart, Liberation Sans and Liberation Mono into viewers/flutter/example"
