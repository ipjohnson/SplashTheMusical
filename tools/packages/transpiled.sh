#!/usr/bin/env bash
# Writes the npm package splash-the-musical and the pub package splash_the_musical, the core, the layout project, the
# viewer kernel and the stm command of src/SplashTheMusical.Commands in TypeScript and Dart, and the npm package
# splash-the-musical-cli, the node host of that command, at the Version of Directory.Build.props.
# tools/packages/ts/check.mjs and tools/packages/dart/check.dart run the functions of the two entry files.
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
# splash-the-musical-icons holds the Iconify JSON that BundledIconsTests.WritesThePacksWhenAsked inflates from
# IconBundle.g.cs, beside tools/packages/icons/src, which looks a name up as BundledIcons does, and
# tools/packages/icons/check.mjs checks it. The pub package splash_the_musical_icons holds the same packs as Dart
# strings, which tools/packages/dart-icons/write-packs.mjs writes, and its tool/check.dart checks it.
#
# The packages go to .artifacts/transpiled/npm, the tarballs, and .artifacts/transpiled/pub, the folder dart pub publish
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
node "$here/ts/check.mjs" "$out/ts"
(cd "$out/ts" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/npm-pack.txt"
tarball="$out/npm/$(tail -n 1 "$out/npm-pack.txt")"
echo "npm pack: $(basename "$tarball"), $(du -k "$tarball" | cut -f1) KB"

echo "npm icons"
rm -rf "$out/icons"
mkdir -p "$out/icons"
cp -R "$here/icons/src" "$here/icons/tsconfig.json" "$here/icons/README.md" "$out/icons/"
cp "$repo/LICENSE" "$repo/THIRD-PARTY-NOTICES.md" "$out/icons/"
# .NET writes the packs from IconBundle.g.cs, so the npm package holds the bytes SplashTheMusical.IconPacks does.
(cd "$repo" && STM_ICON_PACKS_DIR="$out/icons/packs" dotnet run --project tests/SplashTheMusical.Tests -- \
	--filter "FullyQualifiedName=SplashTheMusical.Tests.Icons.BundledIconsTests.WritesThePacksWhenAsked") > "$out/icons-packs.txt" 2>&1 || {
	cat "$out/icons-packs.txt" >&2
	echo "The .NET run that writes the icon packs failed." >&2
	exit 1
}
if [[ ! -f "$out/icons/packs/packs.json" ]]; then
	cat "$out/icons-packs.txt" >&2
	echo "The .NET run wrote no .artifacts/transpiled/icons/packs/packs.json." >&2
	exit 1
fi
node "$here/transpiled.mjs" icons "$out" "$version" "file:$tarball"
(cd "$out/icons" && npm install --no-audit --no-fund --loglevel=error) > "$out/icons-npm-install.txt" 2>&1 || {
	cat "$out/icons-npm-install.txt" >&2
	echo "npm install in .artifacts/transpiled/icons failed." >&2
	exit 1
}
if ! (cd "$out/icons" && npx --no-install tsc -p .) > "$out/icons-tsc.txt" 2>&1; then
	cat "$out/icons-tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$out/icons-tsc.txt" || true) errors in .artifacts/transpiled/icons." >&2
	exit 1
fi
echo "tsc: no error"
node "$here/icons/check.mjs" "$out/icons"
node "$here/transpiled.mjs" icons "$out" "$version" "$version"
(cd "$out/icons" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/icons-npm-pack.txt"
icons_tarball="$out/npm/$(tail -n 1 "$out/icons-npm-pack.txt")"
echo "npm pack: $(basename "$icons_tarball"), $(du -k "$icons_tarball" | cut -f1) KB"

echo "npm CLI"
rm -rf "$out/cli"
mkdir -p "$out/cli"
cp -R "$here/cli/src" "$here/cli/tsconfig.json" "$here/cli/README.md" "$out/cli/"
cp "$repo/LICENSE" "$out/cli/LICENSE"
node "$here/transpiled.mjs" cli "$out" "$version" "file:$tarball" "file:$icons_tarball"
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
# The tarball depends on the library and the icons at their version, as npm publishes them together.
node "$here/transpiled.mjs" cli "$out" "$version" "$version" "$version"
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
# tools/packages/dart/check.dart runs the functions of the entry from a package of its own, so the pub package does not
# hold it.
rm -rf "$out/dart-check"
mkdir -p "$out/dart-check/bin"
cp "$here/dart/check.dart" "$out/dart-check/bin/check.dart"
printf 'name: entry_check\npublish_to: none\nenvironment:\n  sdk: ^3.0.0\ndependencies:\n  splash_the_musical:\n    path: ../dart\n' > "$out/dart-check/pubspec.yaml"
(cd "$out/dart-check" && dart pub get) > "$out/dart-check-get.txt" 2>&1 || {
	cat "$out/dart-check-get.txt" >&2
	echo "dart pub get in .artifacts/transpiled/dart-check failed." >&2
	exit 1
}
if ! (cd "$out/dart-check" && dart analyze --fatal-infos) > "$out/dart-check-analyze.txt" 2>&1; then
	cat "$out/dart-check-analyze.txt" >&2
	echo "dart analyze found issues in tools/packages/dart/check.dart." >&2
	exit 1
fi
(cd "$out/dart-check" && dart run bin/check.dart)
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

# splash_the_musical_icons holds the packs of splash-the-musical-icons as Dart strings, so an app that imports it gets
# the icons with no asset, and one that does not pays nothing. It depends on splash_the_musical at the same version,
# which is not on pub.dev yet, so it is checked over the pub package above with an override and not with a dry run.
echo "pub icons"
rm -rf "$out/dart-icons" "$out/pub-icons"
mkdir -p "$out/dart-icons"
cp -R "$here/dart-icons/lib" "$here/dart-icons/tool" "$here/dart-icons/README.md" "$out/dart-icons/"
cp "$repo/LICENSE" "$repo/THIRD-PARTY-NOTICES.md" "$out/dart-icons/"
sed "s/__VERSION__/$version/g" "$here/dart-icons/pubspec.yaml" > "$out/dart-icons/pubspec.yaml"
node "$here/dart-icons/write-packs.mjs" "$out/icons/packs" "$out/dart-icons/lib/src/packs.dart"
printf 'dependency_overrides:\n  splash_the_musical:\n    path: ../pub\n' > "$out/dart-icons/pubspec_overrides.yaml"
(cd "$out/dart-icons" && dart pub get) > "$out/pub-icons-get.txt" 2>&1 || {
	cat "$out/pub-icons-get.txt" >&2
	echo "dart pub get in .artifacts/transpiled/dart-icons failed." >&2
	exit 1
}
if ! (cd "$out/dart-icons" && dart analyze --fatal-infos) > "$out/pub-icons-analyze.txt" 2>&1; then
	cat "$out/pub-icons-analyze.txt" >&2
	echo "dart analyze found issues in .artifacts/transpiled/dart-icons." >&2
	exit 1
fi
(cd "$out/dart-icons" && dart run tool/check.dart "$repo/src/SplashTheMusical.IconPacks/Generated/icons.txt")
cp -R "$out/dart-icons" "$out/pub-icons"
rm -rf "$out/pub-icons/.dart_tool" "$out/pub-icons/pubspec.lock" "$out/pub-icons/pubspec_overrides.yaml"
echo "Wrote .artifacts/transpiled/npm/$(basename "$tarball"), $(basename "$icons_tarball"), $(basename "$cli_tarball"), .artifacts/transpiled/pub and .artifacts/transpiled/pub-icons of $version."

