#!/usr/bin/env bash
# Writes the npm package splash-the-musical and the pub package splash_the_musical, the core, the layout project, the
# viewer kernel and the stm command of src/SplashTheMusical.Commands in TypeScript and Dart, and the npm package
# splash-the-musical-cli, the node host of that command, at the Version of Directory.Build.props.
# tools/packages/transpiled-svg.sh holds the libraries to .NET's SVGs, and tools/packages/cli-compare.sh the command to
# .NET's stm.
#
# swim, InauguralSwim.Tool as tools/swim/swim.sh installs it, writes both packages from the units that
# tools/packages/transpiled.mjs writes to swim.json. transpiled.mjs then adds the entry files of tools/packages/ts and
# tools/packages/dart, the export lists of the public types of docs/api/SplashTheMusical.txt, the fields that swim's
# manifests leave out, the READMEs, the licence and the notices. tsc compiles the TypeScript, npm pack writes the
# tarball, dart analyze checks the Dart, and dart pub publish --dry-run validates the pub package from a copy outside
# the checkout, because pub leaves out what .gitignore names. It fails on a refusal of swim, an error of tsc or dart
# analyze, and a problem of either registry's validation.
#
# The packages go to .artifacts/transpiled/npm, the tarball, and .artifacts/transpiled/pub, the folder dart pub publish
# sends. The sources they are built from are in .artifacts/transpiled/ts and .artifacts/transpiled/dart.
#
#   tools/packages/transpiled.sh
#   SWIM_ROOT=<folder> tools/packages/transpiled.sh     the checkout of InauguralSwim in that folder, as it is
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/packages"
out="$repo/.artifacts/transpiled"
rm -rf "$out"
mkdir -p "$out/npm"

source "$repo/tools/swim/swim.sh"
swim_setup "$out/setup.txt"

version=$(cd "$repo" && dotnet msbuild src/SplashTheMusical/SplashTheMusical.csproj -getProperty:Version)
echo "Version $version"
node "$here/transpiled.mjs" config "$out" "$version"

echo "swim build"
if ! swim build --config "$out/swim.json" > "$out/build-files.txt" 2> "$out/refused.txt"; then
	sed -e "s|$repo/||g" "$out/refused.txt" >&2
	echo "swim build failed. Its problems are above." >&2
	exit 1
fi
echo "swim build wrote $(wc -l < "$out/build-files.txt" | tr -d ' ') files, with $(grep -c ': warning: ' "$out/refused.txt" || true) warnings in .artifacts/transpiled/refused.txt"

node "$here/transpiled.mjs" finish "$out" "$version"

echo "npm"
(cd "$out/ts" && npm install --no-audit --no-fund --loglevel=error) > "$out/npm-install.txt" 2>&1 || {
	cat "$out/npm-install.txt" >&2
	echo "npm install in .artifacts/transpiled/ts failed." >&2
	exit 1
}
if ! (cd "$out/ts" && npx --no-install tsc -p .) > "$out/tsc.txt" 2>&1; then
	cat "$out/tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$out/tsc.txt" || true) errors in .artifacts/transpiled/ts." >&2
	exit 1
fi
echo "tsc: no error"
(cd "$out/ts" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/npm-pack.txt"
tarball="$out/npm/$(tail -n 1 "$out/npm-pack.txt")"
echo "npm pack: $(basename "$tarball"), $(du -k "$tarball" | cut -f1) KB"

echo "npm CLI"
rm -rf "$out/cli"
mkdir -p "$out/cli"
cp -R "$here/cli/src" "$here/cli/tsconfig.json" "$here/cli/README.md" "$out/cli/"
cp "$repo/LICENSE" "$out/cli/LICENSE"
node "$here/transpiled.mjs" cli "$out" "$version" "file:$tarball"
(cd "$out/cli" && npm install --no-audit --no-fund --loglevel=error) > "$out/cli-npm-install.txt" 2>&1 || {
	cat "$out/cli-npm-install.txt" >&2
	echo "npm install in .artifacts/transpiled/cli failed." >&2
	exit 1
}
if ! (cd "$out/cli" && npx --no-install tsc -p .) > "$out/cli-tsc.txt" 2>&1; then
	cat "$out/cli-tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$out/cli-tsc.txt" || true) errors in .artifacts/transpiled/cli." >&2
	exit 1
fi
echo "tsc: no error"
# The tarball depends on the library at its version, as npm publishes them together.
node "$here/transpiled.mjs" cli "$out" "$version" "$version"
(cd "$out/cli" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/cli-npm-pack.txt"
cli_tarball="$out/npm/$(tail -n 1 "$out/cli-npm-pack.txt")"
echo "npm pack: $(basename "$cli_tarball"), $(du -k "$cli_tarball" | cut -f1) KB"

echo "Dart"
(cd "$out/dart" && dart pub get) > "$out/pub-get.txt" 2>&1 || {
	cat "$out/pub-get.txt" >&2
	echo "dart pub get in .artifacts/transpiled/dart failed." >&2
	exit 1
}
if ! (cd "$out/dart" && dart analyze --fatal-infos) > "$out/analyze.txt" 2>&1; then
	cat "$out/analyze.txt" >&2
	echo "dart analyze found issues in .artifacts/transpiled/dart." >&2
	exit 1
fi
echo "dart analyze: no issue"
copy="$(mktemp -d)"
trap 'rm -rf "$copy"' EXIT
cp -R "$out/dart/." "$copy"
rm -rf "$copy/.dart_tool"
if ! (cd "$copy" && dart pub publish --dry-run) > "$out/pub-dry-run.txt" 2>&1; then
	cat "$out/pub-dry-run.txt" >&2
	echo "dart pub publish --dry-run refused the package." >&2
	exit 1
fi
echo "dart pub publish --dry-run: no warning"
cp -R "$copy" "$out/pub"
rm -rf "$out/pub/.dart_tool" "$out/pub/pubspec.lock"
echo "Wrote .artifacts/transpiled/npm/$(basename "$tarball"), $(basename "$cli_tarball") and .artifacts/transpiled/pub of $version."

