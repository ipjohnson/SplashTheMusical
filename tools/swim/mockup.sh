#!/usr/bin/env bash
# Transpiles the mockup type with InauguralSwim and holds the SVG its TypeScript draws of each mockup case of the corpus
# to .NET's, byte for byte.
#
# It runs tools/swim/check.sh Mockup, which installs swim and fails when swim check prints a problem of
# tools/swim/mockup.swim.json. That file's units are the layout project, the core, which holds the mockup type and the
# Mermaid it renders through, and the probe tests/SplashTheMusical.Tests/Transpile/Mockup. It then writes the TypeScript
# with swim build and compiles it with tsc, which npm installs at the version of the package's package.json, under the
# package's tsconfig.json. node runs tools/swim/mockup/main.mjs on the compiled probe, which renders the case and state
# of each line of tests/SplashTheMusical.Tests/Transpile/mockup-probe.txt from corpus/mockup. .NET's run of the same
# probe writes that file, and MockupProbeTests holds it to .NET. It fails on a refusal of swim, an error of tsc, a probe
# that does not run, and a line that differs from .NET's, and prints the case, the state and the first column that
# differs of each such line. Everything goes to .artifacts/swim-mockup.
#
#   tools/swim/mockup.sh                         the InauguralSwim.Tool of .config/dotnet-tools.json
#   SWIM_ROOT=<folder> tools/swim/mockup.sh      the checkout of InauguralSwim in that folder, as it is
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/swim"
config="$here/mockup.swim.json"
expected="$repo/tests/SplashTheMusical.Tests/Transpile/mockup-probe.txt"
run="$repo/.artifacts/swim-mockup"

for tool in node npm; do
	if ! "$tool" --version > /dev/null 2>&1; then
		echo "This needs $tool on the path." >&2
		exit 1
	fi
done

# check.sh empties the run's folder, installs swim, and runs swim check.
bash "$here/check.sh" Mockup
source "$here/swim.sh"
swim_setup "$run/setup.txt" > /dev/null

echo "swim build"
if ! swim build --config "$config" --target ts > "$run/build-files.txt" 2> "$run/refused.txt"; then
	sed -e "s|$repo/||g" "$run/refused.txt" >&2
	echo "swim build failed. Its problems are above." >&2
	exit 1
fi
echo "swim build wrote $(wc -l < "$run/build-files.txt" | tr -d ' ') files"

if ! (cd "$run/ts" && npm install --no-audit --no-fund --loglevel=error) > "$run/npm.txt" 2>&1; then
	cat "$run/npm.txt" >&2
	echo "tsc: npm install in .artifacts/swim-mockup/ts failed, so tsc did not run." >&2
	exit 1
fi
if ! (cd "$run/ts" && npx --no-install tsc -p .) > "$run/tsc.txt" 2>&1; then
	cat "$run/tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$run/tsc.txt" || true) errors in the TypeScript." >&2
	exit 1
fi
echo "tsc: no error"

echo "node $(node --version)"
cp "$here/mockup/main.mjs" "$run/ts/main.mjs"
if ! (cd "$run/ts" && node main.mjs "$expected" "$repo/corpus/mockup") > "$run/ts.txt"; then
	echo "ts: the probe did not run." >&2
	exit 1
fi

lines="$(wc -l < "$expected" | tr -d ' ')"
if cmp -s "$expected" "$run/ts.txt"; then
	echo "Passed: the TypeScript draws .NET's SVG of the $lines cases and states of mockup-probe.txt."
	exit 0
fi

# Each line is the case, a tab, the state, a tab and the SVG.
awk -F'\t' '
	FILENAME == ARGV[1] { expected[FNR] = $0; e = FNR; next }
	{ actual[FNR] = $0; a = FNR }
	END {
		for (i = 1; i <= (e > a ? e : a); i++) {
			if (expected[i] == actual[i]) {
				continue
			}
			split(i in expected ? expected[i] : actual[i], key, "\t")
			column = 1
			while (substr(expected[i], column, 1) == substr(actual[i], column, 1)) {
				column++
			}
			start = column > 40 ? column - 40 : 1
			printf("ts: line %d, %s in the state \"%s\", differs at column %d. .NET gives \"%s\" and ts gives \"%s\".\n",
				i, key[1], key[2], column, substr(expected[i], start, 100), substr(actual[i], start, 100))
		}
	}' "$expected" "$run/ts.txt" >&2
echo "Failed: the TypeScript draws another SVG than .NET's of a case of mockup-probe.txt." >&2
exit 1
