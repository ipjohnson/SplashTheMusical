#!/usr/bin/env bash
# Draws corpus cases with .NET's stm and with the npm stm of .artifacts/transpiled/npm, which tools/packages/transpiled.sh
# writes, and compares what each writes: the SVG of the attribute output byte for byte, and the PNG by the structural
# similarity of L4.
#
# The npm command is installed from its tarball and the library's, as npm would install them. Both PNGs are drawn at
# scale 2 in Liberation Sans regular and bold, the faces .NET's stm carries, which the npm command takes with --font from
# tools/oracle/fonts. A PNG difference comes from the rasterizer, SkiaSharp against resvg, where the SVGs are the same.
# The oracle's Chromium page scores the PNGs and writes them side by side. Everything goes to .artifacts/cli-compare:
# report.md, sheets/<type>__<case>.png and the files of each case. It fails when a command fails, and not on a
# difference, which report.md lists.
#
#   tools/packages/cli-compare.sh                       the first case of each folder of corpus/
#   tools/packages/cli-compare.sh flowchart/basic,...   the cases named
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/packages"
packages="$repo/.artifacts/transpiled/npm"
out="$repo/.artifacts/cli-compare"
fonts="$repo/tools/oracle/fonts"
rm -rf "$out"
mkdir -p "$out/cases"

library=("$packages"/splash-the-musical-[0-9]*.tgz)
cli=("$packages"/splash-the-musical-cli-*.tgz)
if [[ ! -f "${library[0]}" || ! -f "${cli[0]}" ]]; then
	echo "This needs the tarballs of splash-the-musical and splash-the-musical-cli in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi

cases=()
if [[ -n "${1:-}" ]]; then
	IFS=',' read -r -a cases <<< "$1"
else
	for folder in "$repo"/corpus/*/; do
		first="$(find "$folder" -maxdepth 1 -name '*.mmd' | sort | sed -n 1p)"
		[[ -n "$first" ]] && cases+=("$(basename "$folder")/$(basename "$first" .mmd)")
	done
fi
echo "${#cases[@]} cases"

echo "npm stm: $(basename "${cli[0]}") over $(basename "${library[0]}")"
mkdir -p "$out/node"
printf '{ "name": "cli-compare", "private": true, "dependencies": { "splash-the-musical": "file:%s", "splash-the-musical-cli": "file:%s" }, "overrides": { "splash-the-musical": "$splash-the-musical" } }\n' \
	"${library[0]}" "${cli[0]}" > "$out/node/package.json"
(cd "$out/node" && npm install --no-audit --no-fund --loglevel=error) > "$out/npm-install.txt" 2>&1 || {
	cat "$out/npm-install.txt" >&2
	echo "npm install of the tarballs failed." >&2
	exit 1
}
node_stm() { node "$out/node/node_modules/splash-the-musical-cli/dist/stm.js" "$@"; }

echo ".NET stm"
(cd "$repo" && dotnet build src/SplashTheMusical.Cli -c Release -v q --nologo) > "$out/dotnet-build.txt" 2>&1 || {
	cat "$out/dotnet-build.txt" >&2
	echo "The build of src/SplashTheMusical.Cli failed." >&2
	exit 1
}
dotnet_stm() { dotnet "$repo/.artifacts/bin/SplashTheMusical.Cli/release/stm.dll" "$@"; }

test -d "$repo/tools/oracle/node_modules" || npm ci --prefix "$repo/tools/oracle" --no-audit --no-fund > "$out/oracle-npm.txt" 2>&1

same=()
differ=()
for name in "${cases[@]}"; do
	source="$repo/corpus/$name.mmd"
	if [[ ! -f "$source" ]]; then
		echo "corpus/$name.mmd does not exist." >&2
		exit 1
	fi
	file="${name/\//__}"
	dotnet_stm render "$source" --attributes -o "$out/cases/$file.dotnet.svg" 2> "$out/cases/$file.dotnet.txt" || true
	node_stm render "$source" --attributes -o "$out/cases/$file.node.svg" 2> "$out/cases/$file.node.txt" || true
	dotnet_stm render "$source" -o "$out/cases/$file.dotnet.png" 2>> "$out/cases/$file.dotnet.txt" || true
	node_stm render "$source" -o "$out/cases/$file.node.png" --font "$fonts/LiberationSans-Regular.ttf" --font "$fonts/LiberationSans-Bold.ttf" 2>> "$out/cases/$file.node.txt" || true
	if [[ -f "$out/cases/$file.dotnet.svg" ]] && cmp -s "$out/cases/$file.dotnet.svg" "$out/cases/$file.node.svg"; then
		same+=("$name")
	else
		differ+=("$name")
	fi
done
echo "SVG: ${#same[@]} the same, ${#differ[@]} different"

echo "PNG"
node "$here/cli-compare.mjs" "$out/cases" > "$out/scores.txt"

{
	echo "# The npm stm against .NET's stm"
	echo
	echo "$(basename "${cli[0]}") over $(basename "${library[0]}"), against src/SplashTheMusical.Cli, on ${#cases[@]} corpus cases."
	echo "Both PNGs are drawn at scale 2 in Liberation Sans. Written by tools/packages/cli-compare.sh."
	echo
	echo "The SVG of the attribute output is the same in ${#same[@]} cases and differs in ${#differ[@]}."
	echo
	if [[ ${#differ[@]} -gt 0 ]]; then
		echo "| Case | First differing byte |"
		echo "|---|---:|"
		for name in "${differ[@]}"; do
			file="${name/\//__}"
			at="$(cmp "$out/cases/$file.dotnet.svg" "$out/cases/$file.node.svg" 2>&1 | sed -n -e 's/.*differ: \(char\|byte\) \([0-9]*\).*/\2/p')"
			echo "| $name | ${at:-a file is missing} |"
		done
		echo
	fi
	echo "| Case | PNG similarity | Worst region |"
	echo "|---|---:|---:|"
	awk -F'\t' '{ sub("__", "/", $1); printf("| %s | %s | %s |\n", $1, $2, ($3 == "" ? "" : $3)) }' "$out/scores.txt"
} > "$out/report.md"
cat "$out/report.md"
