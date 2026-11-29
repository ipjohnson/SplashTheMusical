#!/usr/bin/env bash
# Draws every .svg file of a folder through flutter_svg with test/probe_test.dart, and fails when flutter_svg discards
# an element or a value of one, or cannot draw a file. README.md describes the probe.
#
#   check.sh <svg-folder> [png-folder]
#
# The PNGs go to png-folder, .artifacts/flutter-probe/png by default.
set -euo pipefail

if [ $# -lt 1 ] || [ $# -gt 2 ]; then
	echo "usage: check.sh <svg-folder> [png-folder]" >&2
	exit 2
fi

if ! command -v flutter >/dev/null 2>&1; then
	echo "flutter-probe: flutter is not on PATH. Install the Flutter SDK and add its bin folder to PATH, such as" >&2
	echo "  export PATH=\"\$HOME/flutter/flutter/bin:\$PATH\"" >&2
	exit 2
fi

probe="$(cd "$(dirname "$0")" && pwd)"
repo="$(cd "$probe/../.." && pwd)"
if [ ! -d "$1" ]; then
	echo "flutter-probe: $1 is not a folder" >&2
	exit 2
fi
input="$(cd "$1" && pwd)"
output="${2:-$repo/.artifacts/flutter-probe/png}"
mkdir -p "$output"
output="$(cd "$output" && pwd)"

count=$(find "$input" -maxdepth 1 -name '*.svg' | wc -l | tr -d ' ')
if [ "$count" = 0 ]; then
	echo "flutter-probe: $input holds no .svg file" >&2
	exit 2
fi

log="$output/flutter-test.log"
cd "$probe"
flutter pub get >/dev/null
status=0
SVG_PROBE_IN="$input" SVG_PROBE_OUT="$output" flutter test --reporter expanded test/probe_test.dart >"$log" 2>&1 || status=$?

# The Dart test prints "== <name>" before each file, so a line flutter_svg prints after it is about that file.
problems=$(awk '
	/^== / { file = substr($0, 4) ".svg"; next }
	/unhandled element </ { match($0, /<[^>]*>/); print file ": unhandled element " substr($0, RSTART, RLENGTH); next }
	/^(Shell: )?Warning: / { sub(/^Shell: /, ""); print file ": " $0; next }
	/^!! / { sub(/^!! [^:]*: /, ""); print file ": not drawn: " $0 }
' "$log")

if [ -n "$problems" ]; then
	echo "$problems"
fi
if [ "$status" -ne 0 ] && [ -z "$problems" ]; then
	tail -n 40 "$log"
	echo "flutter-probe: flutter test failed with exit code $status. The log is $log" >&2
fi
if [ "$status" -ne 0 ] || [ -n "$problems" ]; then
	echo "flutter-probe: flutter_svg does not draw $input in full" >&2
	exit 1
fi
echo "flutter-probe: flutter_svg drew each of the $count .svg files of $input in full. The PNGs are in $output"
