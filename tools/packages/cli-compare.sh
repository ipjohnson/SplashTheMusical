#!/usr/bin/env bash
# Runs .NET's stm and the npm stm of .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes, on the same
# commands, and compares what each gives: stdout, stderr, the exit code and every file it writes, byte for byte, and
# each PNG by the structural similarity of L4.
#
# Each corpus case is run as render to stdout, render --attributes -o render.svg, parse, format, format -o format.mmd
# and, but with --no-png, render -o render.png in Liberation Sans regular and bold from tools/oracle/fonts, which both
# commands take with --font. A PNG difference comes from the rasterizer, SkiaSharp against resvg, so a PNG is scored and
# not compared byte for byte. The oracle's Chromium page scores the PNGs and writes them side by side. The checks of
# the command line, such as help, version, the usage errors and a missing file, are run once, as the case `cli`.
#
# The corpus cases of icon_cases name icons of the packs of SplashTheMusical.IconPacks, which the npm stm draws from
# splash-the-musical-icons, and the check `icons` of `cli` names one of each prefix in each form and names that neither
# command knows.
#
# The npm command is installed from its tarball, the library's and the icons', as npm would install them. Each command runs in a
# folder of its own, with its input named by the same absolute path, so the two write the same messages. Everything goes
# to .artifacts/cli-compare: report.md, the folders of each case under cases, and with PNGs sheets/<type>__<case>.png.
#
# It fails when a case differs and tools/packages/cli-compare-differences.txt does not list it, and when a case that
# file lists is the same, so a fix removes its line. A PNG score fails nothing.
#
#   tools/packages/cli-compare.sh                         the first .mmd or .mockup case of each folder of corpus/,
#                                                         the cases of icon_cases and the ones
#                                                         cli-compare-differences.txt lists
#   tools/packages/cli-compare.sh flowchart/basic,...     the cases named
#   tools/packages/cli-compare.sh --no-png [cases]        without the PNGs, so without Chromium, as CI runs it
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/packages"
packages="$repo/.artifacts/transpiled/npm"
out="$repo/.artifacts/cli-compare"
fonts="$repo/tools/oracle/fonts"
known="$here/cli-compare-differences.txt"

png=true
if [[ "${1:-}" == "--no-png" ]]; then
	png=false
	shift
fi

rm -rf "$out"
mkdir -p "$out/cases"

library=("$packages"/splash-the-musical-[0-9]*.tgz)
icons=("$packages"/splash-the-musical-icons-*.tgz)
cli=("$packages"/splash-the-musical-cli-*.tgz)
if [[ ! -f "${library[0]}" || ! -f "${icons[0]}" || ! -f "${cli[0]}" ]]; then
	echo "This needs the tarballs of splash-the-musical, splash-the-musical-icons and splash-the-musical-cli in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi

# The file of a case, its .mmd or its .mockup.
source_of() {
	if [[ -f "$repo/corpus/$1.mmd" ]]; then echo "$repo/corpus/$1.mmd"; else echo "$repo/corpus/$1.mockup"; fi
}

# Corpus cases that name icons: logos in an architecture diagram, a tree view and a mockup, Font Awesome's fa, fas and fab
# in flowchart labels, and fa in icon shapes.
icon_cases=(
	architecture/docs-architecture-006
	architecture/stm-architecture-everything
	flowchart/docs-flowchart-069
	flowchart/docs-flowchart-115
	flowchart/e2e-flowchart-pr-check-5-icon-shape-bundled
	flowchart/e2e-flowchart-visual-check-should-render-multiple-aws-icons-with-rect-elements-in-a-flowchart
	flowchart/mermaider-spec-flowchart-fontawesome-labels
	treeView/docs-treeView-002
	mockup/icon
)

cases=()
if [[ -n "${1:-}" ]]; then
	IFS=',' read -r -a cases <<< "$1"
else
	for folder in "$repo"/corpus/*/; do
		first="$(find "$folder" -maxdepth 1 \( -name '*.mmd' -o -name '*.mockup' \) | sort | sed -n 1p)"
		[[ -n "$first" ]] && cases+=("$(basename "$folder")/$(basename "${first%.*}")")
	done
	cases+=("${icon_cases[@]}")
	# The known differences too, so a fix of one shows.
	while IFS=$'\t' read -r name _; do
		[[ -n "$name" && "$name" != \#* && "$name" != cli ]] && cases+=("$name")
	done < "$known"
	unique=()
	while IFS= read -r name; do unique+=("$name"); done < <(printf '%s\n' "${cases[@]}" | awk '!seen[$0]++')
	cases=("${unique[@]}")
fi
for name in "${cases[@]}"; do
	if [[ ! -f "$(source_of "$name")" ]]; then
		echo "corpus/$name.mmd and corpus/$name.mockup do not exist." >&2
		exit 1
	fi
done
echo "${#cases[@]} cases"

echo "npm stm: $(basename "${cli[0]}") over $(basename "${library[0]}") and $(basename "${icons[0]}")"
mkdir -p "$out/node"
printf '{ "name": "cli-compare", "private": true, "dependencies": { "splash-the-musical": "file:%s", "splash-the-musical-icons": "file:%s", "splash-the-musical-cli": "file:%s" }, "overrides": { "splash-the-musical": "$splash-the-musical", "splash-the-musical-icons": "$splash-the-musical-icons" } }\n' \
	"${library[0]}" "${icons[0]}" "${cli[0]}" > "$out/node/package.json"
(cd "$out/node" && npm install --no-audit --no-fund --loglevel=error) > "$out/npm-install.txt" 2>&1 || {
	cat "$out/npm-install.txt" >&2
	echo "npm install of the tarballs failed." >&2
	exit 1
}
node_stm=(node "$out/node/node_modules/splash-the-musical-cli/dist/stm.js")

echo ".NET stm"
(cd "$repo" && dotnet build src/SplashTheMusical.Cli -c Release -v q --nologo) > "$out/dotnet-build.txt" 2>&1 || {
	cat "$out/dotnet-build.txt" >&2
	echo "The build of src/SplashTheMusical.Cli failed." >&2
	exit 1
}
dotnet_stm=(dotnet "$repo/.artifacts/bin/SplashTheMusical.Cli/release/stm.dll")

# run <folder> <check> [stdin file] -- <args>: runs both commands in <folder>/dotnet and <folder>/node, with the stdout,
# stderr and exit code of each in <check>.stdout, <check>.stderr and <check>.code.
run() {
	local folder="$1" check="$2" stdin=/dev/null
	shift 2
	if [[ "$1" != "--" ]]; then
		stdin="$1"
		shift
	fi
	shift
	local side code
	for side in dotnet node; do
		mkdir -p "$folder/$side"
		local command=("${dotnet_stm[@]}")
		[[ "$side" == node ]] && command=("${node_stm[@]}")
		code=0
		(cd "$folder/$side" && "${command[@]}" "$@" < "$stdin" > "$check.stdout" 2> "$check.stderr") || code=$?
		echo "$code" > "$folder/$side/$check.code"
	done
}

# The files of a case's two folders that differ, a file only one of them wrote included, without the PNGs.
differences() {
	local folder="$1"
	(
		cd "$folder"
		{ (cd dotnet && find . -type f ! -name '*.png'); (cd node && find . -type f ! -name '*.png'); } | sed -e 's|^\./||' | sort -u |
			while read -r file; do
				cmp -s "dotnet/$file" "node/$file" || echo "$file"
			done
	)
}

echo "cli"
cli_folder="$out/cases/cli"
mkdir -p "$cli_folder"
sample="$repo/corpus/flowchart/docs-flowchart-001.mmd"
printf '{\n  // A comment, which stm takes.\n  "theme": "forest",\n  "fontFamily": "monospace",\n}\n' > "$cli_folder/config.json"
printf '[1, 2]\n' > "$cli_folder/array.json"
{
	echo 'flowchart LR'
	n=0
	for icon in material-symbols:inbox material-symbols:inbox-outline logos:aws-lambda fa:car fas:bell fab:github \
		@iconify:logos:kubernetes fab-github mermaid-architecture:database \
		material-symbols:no-such-icon material-symbols-inbox fa:fa-car other:car car logos: @logos:aws a:logos:aws:x; do
		n=$((n + 1))
		echo "  i$n@{ icon: \"$icon\", label: \"$icon\" }"
	done
} > "$cli_folder/icons.mmd"
run "$cli_folder" help -- help
run "$cli_folder" help-option -- --help
run "$cli_folder" version -- version
run "$cli_folder" none --
run "$cli_folder" unknown -- draw
run "$cli_folder" version-argument -- version x
run "$cli_folder" option-missing -- render -o
run "$cli_folder" option-twice -- render --theme dark --theme dark
run "$cli_folder" option-of-render -- parse --theme dark
run "$cli_folder" two-inputs -- format a.mmd b.mmd
run "$cli_folder" png-without-file -- render --png
run "$cli_folder" scale-without-png -- render --scale 2
run "$cli_folder" scale-not-number -- render -o a.png --scale two
run "$cli_folder" font-without-png -- render --font a.ttf
run "$cli_folder" png-animated -- render --animated -o a.png
run "$cli_folder" animated-without-folder -- render --animated
run "$cli_folder" no-look -- render "$sample" --look plaid
run "$cli_folder" no-theme -- render "$sample" --theme plaid
run "$cli_folder" no-file -- render "$cli_folder/missing.mmd"
run "$cli_folder" no-folder -- render "$cli_folder/missing/a.mmd"
run "$cli_folder" no-output-folder -- render "$sample" -o "$cli_folder/missing/a.svg"
run "$cli_folder" no-config -- render "$sample" --config "$cli_folder/missing.json"
run "$cli_folder" config-not-object -- render "$sample" --config "$cli_folder/array.json"
run "$cli_folder" config -- render "$sample" --config "$cli_folder/config.json" --theme dark
run "$cli_folder" look -- render "$sample" --look calm-dark --attributes
run "$cli_folder" stdin "$sample" -- render
run "$cli_folder" stdin-dash "$sample" -- format -
run "$cli_folder" not-mermaid -- parse "$cli_folder/config.json"
run "$cli_folder" no-endings -- render "$sample" --ending first
run "$cli_folder" state-not-mockup -- render "$sample" --state first
run "$cli_folder" icons -- render "$cli_folder/icons.mmd"

for name in "${cases[@]}"; do
	echo "$name"
	source="$(source_of "$name")"
	folder="$out/cases/${name/\//__}"
	run "$folder" render -- render "$source"
	run "$folder" render-attributes -- render "$source" --attributes -o render.svg
	run "$folder" parse -- parse "$source"
	run "$folder" format -- format "$source"
	run "$folder" format-file -- format "$source" -o format.mmd
	if [[ "$png" == true ]]; then
		run "$folder" render-png -- render "$source" -o render.png --font "$fonts/LiberationSans-Regular.ttf" --font "$fonts/LiberationSans-Bold.ttf"
	fi
done

# Each line of the known differences is a case, a tab, its cause, a tab and its issue, such as #932.
known_cause() { awk -F'\t' -v name="$1" '!/^#/ && $1 == name { print $2 " (" $3 ")"; exit }' "$known"; }

same=()
differ=()
listed=()
unlisted=()
fixed=()
for name in cli "${cases[@]}"; do
	folder="$out/cases/${name/\//__}"
	files="$(differences "$folder" | tr '\n' ' ')"
	cause="$(known_cause "$name")"
	if [[ -z "$files" ]]; then
		same+=("$name")
		[[ -n "$cause" ]] && fixed+=("$name")
	else
		differ+=("$name|$files")
		if [[ -n "$cause" ]]; then listed+=("$name"); else unlisted+=("$name"); fi
	fi
done
echo "${#same[@]} cases the same, ${#differ[@]} different, ${#unlisted[@]} of them not in tools/packages/cli-compare-differences.txt"

if [[ "$png" == true ]]; then
	echo "PNG"
	mkdir -p "$out/png"
	for name in "${cases[@]}"; do
		file="${name/\//__}"
		for side in dotnet node; do
			[[ -f "$out/cases/$file/$side/render.png" ]] && cp "$out/cases/$file/$side/render.png" "$out/png/$file.$side.png"
		done
	done
	test -d "$repo/tools/oracle/node_modules" || npm ci --prefix "$repo/tools/oracle" --no-audit --no-fund > "$out/oracle-npm.txt" 2>&1
	node "$here/cli-compare.mjs" "$out/png" > "$out/scores.txt"
	mv "$out/png/sheets" "$out/sheets"
fi

{
	echo "# The npm stm against .NET's stm"
	echo
	echo "$(basename "${cli[0]}") over $(basename "${library[0]}") and $(basename "${icons[0]}"), against src/SplashTheMusical.Cli, on ${#cases[@]} corpus cases and the checks of the command line, \`cli\`."
	echo "Written by tools/packages/cli-compare.sh."
	echo
	echo "stdout, stderr, the exit code and the files written are the same in $((${#same[@]})) of $((${#cases[@]} + 1)), and differ in ${#differ[@]}."
	echo
	if [[ ${#differ[@]} -gt 0 ]]; then
		echo "| Case | Files that differ | Known cause |"
		echo "|---|---|---|"
		for entry in ${differ[@]+"${differ[@]}"}; do
			name="${entry%%|*}"
			echo "| $name | ${entry#*|} | $(known_cause "$name") |"
		done
		echo
	fi
	if [[ "$png" == true ]]; then
		echo "Both PNGs are drawn at scale 2 in Liberation Sans."
		echo
		echo "| Case | PNG similarity | Worst region |"
		echo "|---|---:|---:|"
		awk -F'\t' '{ sub("__", "/", $1); printf("| %s | %s | %s |\n", $1, $2, ($3 == "" ? "" : $3)) }' "$out/scores.txt"
	fi
} > "$out/report.md"
cat "$out/report.md"

status=0
for name in ${unlisted[@]+"${unlisted[@]}"}; do
	echo "$name differs between .NET's stm and the npm stm, and tools/packages/cli-compare-differences.txt does not list it. Its files are in .artifacts/cli-compare/cases/${name/\//__}." >&2
	status=1
done
for name in ${fixed[@]+"${fixed[@]}"}; do
	echo "$name is the same in both commands, and tools/packages/cli-compare-differences.txt lists it. Remove its line." >&2
	status=1
done
exit $status
