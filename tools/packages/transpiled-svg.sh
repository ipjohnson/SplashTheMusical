#!/usr/bin/env bash
# Holds the packages that tools/packages/transpiled.sh writes to .NET's SVGs: the tarball of .artifacts/transpiled/npm and
# the pub package of .artifacts/transpiled/pub, as they would be published.
#
# The probe renders each source of tests/SplashTheMusical.Tests/Transpile/App/AppProbe.cs through the package's
# renderSvg, in the stylesheet output and in the attribute output, from an npm project that installs the tarball and a
# Dart program that depends on the pub package by its path. Each target's lines must be the lines that
# AppProbeTests.WritesTheFilesWhenAsked writes from .NET. It fails on a line that differs, and prints each with both
# values. Everything goes to .artifacts/transpiled-svg.
#
#   tools/packages/transpiled-svg.sh
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/packages"
packages="$repo/.artifacts/transpiled"
out="$repo/.artifacts/transpiled-svg"
rm -rf "$out"
mkdir -p "$out"

tarballs=("$packages"/npm/splash-the-musical-[0-9]*.tgz)
if [[ ${#tarballs[@]} -ne 1 || ! -f "${tarballs[0]}" || ! -f "$packages/pub/pubspec.yaml" ]]; then
	echo "This needs one tarball in .artifacts/transpiled/npm and the pub package in .artifacts/transpiled/pub, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi
tarball="${tarballs[0]}"
echo "npm: $(basename "$tarball")"
echo "pub: $(sed -n -e 's/^version: //p' "$packages/pub/pubspec.yaml")"

echo ".NET"
(cd "$repo" && STM_APP_PROBE_DIR="$out" dotnet run --project tests/SplashTheMusical.Tests -- \
	--filter "FullyQualifiedName=SplashTheMusical.Tests.Transpile.AppProbeTests.WritesTheFilesWhenAsked") > "$out/dotnet-run.txt" 2>&1 || {
	cat "$out/dotnet-run.txt" >&2
	echo "The .NET run of the probe failed." >&2
	exit 1
}
echo ".NET: $(wc -l < "$out/dotnet.txt" | tr -d ' ') lines"

mkdir -p "$out/node"
cp "$here/probe/main.mjs" "$out/node/main.mjs"
printf '{ "name": "probe", "private": true, "type": "module", "dependencies": { "splash-the-musical": "file:%s" } }\n' "$tarball" > "$out/node/package.json"
(cd "$out/node" && npm install --no-audit --no-fund --loglevel=error > /dev/null)
node "$out/node/main.mjs" "$out/sources.txt" > "$out/node.txt"
node "$out/node/main.mjs" "$out/sources.txt" attributes > "$out/node-attributes.txt"

mkdir -p "$out/dart/bin"
cp "$here/probe/main.dart" "$out/dart/bin/main.dart"
printf 'name: probe\npublish_to: none\nenvironment:\n  sdk: ^3.0.0\ndependencies:\n  splash_the_musical:\n    path: %s\n' "$packages/pub" > "$out/dart/pubspec.yaml"
(cd "$out/dart" && dart pub get > /dev/null && dart compile exe -o probe bin/main.dart > /dev/null)
"$out/dart/probe" "$out/sources.txt" > "$out/dart.txt"
"$out/dart/probe" "$out/sources.txt" attributes > "$out/dart-attributes.txt"

failed=()
for target in node dart node-attributes dart-attributes; do
	case "$target" in
		*-attributes) expected="$out/dotnet-attributes.txt" ;;
		*) expected="$out/dotnet.txt" ;;
	esac
	if cmp -s "$expected" "$out/$target.txt"; then
		echo "$target: the $(wc -l < "$expected" | tr -d ' ') lines are .NET's"
	else
		awk -v target="$target" '
			FILENAME == ARGV[1] { expected[FNR] = $0; e = FNR; next }
			{ actual[FNR] = $0; a = FNR }
			END {
				for (i = 1; i <= (e > a ? e : a); i++) {
					if (expected[i] != actual[i]) {
						printf("%s: line %d differs. .NET gives %.120s and %s gives %.120s.\n", target, i, expected[i], target, actual[i])
					}
				}
			}' "$expected" "$out/$target.txt" >&2
		failed+=("$target")
	fi
done
if [[ ${#failed[@]} -gt 0 ]]; then
	echo "Failed: ${failed[*]}." >&2
	exit 1
fi
echo "Passed: both packages draw .NET's SVGs in both outputs."
