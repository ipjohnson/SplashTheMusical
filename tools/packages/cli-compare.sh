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
# An animated case, `animate:<file>` with the file's path from the repository without its extension, is run as animate
# --expand, --resolve, --check and --check --json, render --animated -o animated and render --bundle. The animated cases
# are the corpus cases that name an animation, such as a flowchart's edge animation, and the files with an animation:
# block of tests/SplashTheMusical.Tests/Fixtures/Animation and of the site's examples. A mockup case, `mockup:<case>` of
# corpus/mockup, or `mockup:html/<case>` of its html twins, is run as mockup --check, mockup --check --json, and render
# --state of each state its states: line names.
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
#                                                         every animated case and mockup case, the cases of
#                                                         icon_cases and the ones cli-compare-differences.txt lists
#   tools/packages/cli-compare.sh flowchart/basic,...     the cases named, such as animate:corpus/flowchart/docs-flowchart-088
#                                                         or mockup:align
#   tools/packages/cli-compare.sh --no-png [cases]        without the PNGs, so without Chromium, as CI runs it
#   tools/packages/cli-compare.sh --part 1/2 [cases]      the first of two parts of the cases above, with `cli` as one of
#                                                         them. The two parts together are every case, each once. CI
#                                                         runs each part in a job of its own
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/packages"
packages="$repo/.artifacts/transpiled/npm"
out="$repo/.artifacts/cli-compare"
fonts="$repo/tools/oracle/fonts"
known="$here/cli-compare-differences.txt"

png=true
part=1
parts=1
while [[ "${1:-}" == --* ]]; do
	case "$1" in
		--no-png) png=false ;;
		--part)
			shift
			if [[ ! "${1:-}" =~ ^([1-9][0-9]*)/([1-9][0-9]*)$ || ${BASH_REMATCH[1]} -gt ${BASH_REMATCH[2]} ]]; then
				echo "--part takes a part and the number of parts, such as 1/2." >&2
				exit 1
			fi
			part="${BASH_REMATCH[1]}"
			parts="${BASH_REMATCH[2]}"
			;;
		*)
			echo "There is no option $1." >&2
			exit 1
			;;
	esac
	shift
done

rm -rf "$out"
mkdir -p "$out/cases" "$out/claims"

library=("$packages"/splash-the-musical-[0-9]*.tgz)
icons=("$packages"/splash-the-musical-icons-*.tgz)
cli=("$packages"/splash-the-musical-cli-*.tgz)
if [[ ! -f "${library[0]}" || ! -f "${icons[0]}" || ! -f "${cli[0]}" ]]; then
	echo "This needs the tarballs of splash-the-musical, splash-the-musical-icons and splash-the-musical-cli in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi

# The file of a case, its .mmd or its .mockup: of corpus/ for a corpus case or mockup:<case>, and of the repository for
# animate:<file>.
source_of() {
	local base
	case "$1" in
		animate:*) base="$repo/${1#animate:}" ;;
		mockup:*) base="$repo/corpus/mockup/${1#mockup:}" ;;
		*) base="$repo/corpus/$1" ;;
	esac
	if [[ -f "$base.mmd" ]]; then echo "$base.mmd"; else echo "$base.mockup"; fi
}

# The folder of a case's files in .artifacts/cli-compare/cases.
folder_of() {
	local name="${1//\//__}"
	echo "$out/cases/${name//:/__}"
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
	while read -r file; do
		file="${file#"$repo"/}"
		cases+=("animate:${file%.*}")
	done < <(
		{
			grep -rliE 'animat' "$repo/corpus" --include='*.mmd'
			grep -lE '^animation:' "$repo"/tests/SplashTheMusical.Tests/Fixtures/Animation/*.mmd "$repo"/tests/SplashTheMusical.Tests/Fixtures/Animation/*.mockup \
				"$repo"/site/.vitepress/theme/examples/*.mmd "$repo"/site/.vitepress/theme/examples/*.mockup
		} | sort
	)
	for file in "$repo"/corpus/mockup/*.mockup "$repo"/corpus/mockup/html/*.mockup; do
		file="${file#"$repo"/corpus/mockup/}"
		cases+=("mockup:${file%.*}")
	done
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
		file="$(source_of "$name")"
		file="${file%.*}"
		echo "${file#"$repo"/}.mmd and ${file#"$repo"/}.mockup do not exist." >&2
		exit 1
	fi
done

# Every parts-th case, so a run of like cases, such as the animated ones, spreads over the parts.
all=(cli "${cases[@]}")
names=()
for ((i = part - 1; i < ${#all[@]}; i += parts)); do names+=("${all[$i]}"); done
if [[ ${#names[@]} -eq 0 ]]; then
	echo "Part $part of $parts has no case, because there are ${#all[@]}." >&2
	exit 1
fi
echo "${#names[@]} cases, part $part of $parts of ${#all[@]}"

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

# The checks of the command line, the case `cli`. They run one after another, beside the other cases.
run_cli() {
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
run "$cli_folder" avro -- render "$repo/corpus/avro/order.avsc" --focus customer
run "$cli_folder" avro-format -- format "$repo/corpus/avro/order.avsc"
run "$cli_folder" graphql -- render "$repo/corpus/graphql/shop.graphql" --focus 'Query > orders'
run "$cli_folder" graphql-format -- format "$repo/corpus/graphql/shop.graphql"
run "$cli_folder" graphql-warnings -- parse "$repo/corpus/graphql/split.graphql"
run "$cli_folder" protobuf -- render "$repo/corpus/protobuf/orders.proto" --focus 'OrderService > Watch > response'
run "$cli_folder" protobuf-format -- format "$repo/corpus/protobuf/orders.proto"
run "$cli_folder" xsd -- render "$repo/corpus/xsd/nested.xsd" --focus Painting
run "$cli_folder" xsd-format -- format "$repo/corpus/xsd/orders.xsd"
run "$cli_folder" xsd-warnings -- parse "$repo/corpus/xsd/library.xsd"
run "$cli_folder" wsdl -- render "$repo/corpus/wsdl/orders.wsdl" --focus 'OrderService > OrdersPort > PlaceOrder > input > body'
run "$cli_folder" wsdl-format -- format "$repo/corpus/wsdl/orders.wsdl"
run "$cli_folder" wsdl-warnings -- parse "$repo/corpus/wsdl/split.wsdl"
run "$cli_folder" sql -- render "$repo/corpus/sql/ends.sql"
run "$cli_folder" sql-words -- render "$repo/corpus/sql/words.sql"
run "$cli_folder" sql-format -- format "$repo/corpus/sql/museum.sql"
flow="$repo/tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.mmd"
stated="$repo/corpus/mockup/$(cd "$repo/corpus/mockup" && grep -l '^states:' -- *.mockup | sort | sed -n 1p)"
# The block of AnimationEndingTests, with two endings.
printf '%s\n' '---' 'animation:' '  steps:' '    - label: A request reaches API 1' '      travel: Client -> Balancer -> API 1 "GET /orders"' \
	'  endings:' '    - name: Happy path' '      as: ok' '      steps:' '        - travel: API 1 -> DB "query"' \
	'        - travel: DB -> API 1 -> Balancer -> Client "200 OK"' '    - name: API 1 times out' '      as: fail' '      steps:' \
	'        - highlight: API 1' '          label: API 1 hangs' '        - mark: { API 1: fail }' '          badge: { at: API 1, text: timeout, as: fail }' \
	'---' 'flowchart LR' '  Client --> Balancer --> a1[API 1]' '  a1 --> DB' '  DB --> a1' '  a1 --> Balancer' '  Balancer --> Client' > "$cli_folder/endings.mmd"
run "$cli_folder" animate-none -- animate
run "$cli_folder" animate-two-modes -- animate --expand --check
run "$cli_folder" animate-json-of-expand -- animate --expand --json
run "$cli_folder" animate-json-twice -- animate --check --json --json
run "$cli_folder" animate-option -- animate --check --plain
run "$cli_folder" animate-two-inputs -- animate --check a.mmd b.mmd
run "$cli_folder" animate-no-file -- animate --check "$cli_folder/missing.mmd"
run "$cli_folder" animate-stdin "$flow" -- animate --resolve
run "$cli_folder" animate-stdin-dash "$flow" -- animate --check -
run "$cli_folder" animate-no-block -- animate --resolve "$sample"
run "$cli_folder" animate-not-mermaid -- animate --check "$cli_folder/config.json"
run "$cli_folder" animate-endings -- animate --resolve "$cli_folder/endings.mmd"
run "$cli_folder" mockup-reference -- mockup --reference
run "$cli_folder" mockup-none -- mockup
run "$cli_folder" mockup-two-modes -- mockup --reference --check
run "$cli_folder" mockup-reference-input -- mockup --reference "$stated"
run "$cli_folder" mockup-json-of-reference -- mockup --reference --json
run "$cli_folder" mockup-option -- mockup --check --plain
run "$cli_folder" mockup-no-file -- mockup --check "$cli_folder/missing.mockup"
run "$cli_folder" mockup-stdin "$stated" -- mockup --check
run "$cli_folder" mockup-not-mockup -- mockup --check "$sample"
spec="$repo/corpus/openapi/form-bodies.yaml"
run "$cli_folder" mockup-from-schema -- mockup --from-schema "$repo/corpus/jsonschema/form-long.yaml" --width 360
run "$cli_folder" mockup-from-body -- mockup --from-schema "$spec" --focus '/orders > POST > body'
run "$cli_folder" mockup-from-spec -- mockup --from-schema "$spec"
run "$cli_folder" mockup-from-schema-stop -- mockup --from-schema "$spec" --focus '/orders > PUT'
# A figure with a warning, and a source with no keyword.
figure="$repo/corpus/figure/online-order.figure"
printf '%s\n' 'figure A' path: '  one: First.' '  two' > "$cli_folder/bare.figure"
printf '%s\n' path: '  one: First.' > "$cli_folder/no-keyword.figure"
run "$cli_folder" figure-reference -- figure --reference
run "$cli_folder" figure-none -- figure
run "$cli_folder" figure-two-modes -- figure --reference --check
run "$cli_folder" figure-check -- figure --check "$figure"
run "$cli_folder" figure-check-warning -- figure --check "$cli_folder/bare.figure"
run "$cli_folder" figure-check-json -- figure --check --json "$cli_folder/no-keyword.figure"
run "$cli_folder" figure-not-figure -- figure --check "$sample"
printf '%s\n' 'flowchart LR' '  a["Build: The compiler runs."] -->|failed| b[Mend]:::runner --> a' '  a --> c[Deploy]' > "$cli_folder/build.mmd"
run "$cli_folder" figure-from-flowchart -- figure --from-flowchart "$cli_folder/build.mmd"
run "$cli_folder" figure-from-figure -- figure --from-flowchart "$figure"
run "$cli_folder" figure-parse -- parse "$figure"
run "$cli_folder" figure-format -- format "$figure"
run "$cli_folder" figure-render -- render "$figure"
# A library, a source that uses it and a library with a problem, for a registry's file options.
printf '%s\n' mockup components: '  Chip:' '    props:' '      text:' '      tone: info' '    body:' '      - .chip:' \
	'          - slot: lead' '          - span: $text' > "$cli_folder/app.mockup"
printf '%s\n' mockup 'use: [app]' body: '  - Chip: Blocked' > "$cli_folder/uses.mockup"
printf '%s\n' mockup components: '  Bad:' '    body:' '      - detials: x' > "$cli_folder/bad-library.mockup"
run "$cli_folder" mockup-library -- render "$cli_folder/uses.mockup" --library "app=$cli_folder/app.mockup"
run "$cli_folder" mockup-library-problem -- render "$cli_folder/uses.mockup" --library "app=$cli_folder/bad-library.mockup"
run "$cli_folder" mockup-check-library -- mockup --check "$cli_folder/uses.mockup" --json --library "app=$cli_folder/bad-library.mockup"
run "$cli_folder" mockup-components -- mockup --components --library "app=$cli_folder/app.mockup"
run "$cli_folder" mockup-components-json -- mockup --components --json --library "app=$cli_folder/app.mockup"
run "$cli_folder" state-unknown -- render "$stated" --state Nowhere
run "$cli_folder" animated-still -- render --animated "$sample" -o still
run "$cli_folder" bundle-still -- render --bundle "$sample"
run "$cli_folder" bundle-file -- render --bundle "$flow" -o bundle.json
run "$cli_folder" bundle-stdin "$flow" -- render --bundle -
run "$cli_folder" animated-slash -- render --animated "$flow" -o slash/
run "$cli_folder" animated-nested -- render --animated "$flow" -o nested/a/b
run "$cli_folder" animated-onto-file -- render --animated "$flow" -o "$cli_folder/config.json"
run "$cli_folder" animated-endings -- render --animated "$cli_folder/endings.mmd" -o endings
run "$cli_folder" animated-ending -- render --animated "$cli_folder/endings.mmd" -o ending --ending "API 1 times out"
run "$cli_folder" bundle-ending -- render --bundle "$cli_folder/endings.mmd" --ending "Happy path"
run "$cli_folder" no-ending -- render --bundle "$cli_folder/endings.mmd" --ending Sad
}

# run_case <name>: the checks of one case, in its folder.
run_case() {
	local name="$1" source folder states state i
	source="$(source_of "$name")"
	folder="$(folder_of "$name")"
	case "$name" in
		animate:*)
			run "$folder" animate-expand -- animate --expand "$source"
			run "$folder" animate-resolve -- animate --resolve "$source"
			run "$folder" animate-check -- animate --check "$source"
			run "$folder" animate-check-json -- animate --check "$source" --json
			run "$folder" render-animated -- render --animated "$source" -o animated
			run "$folder" render-bundle -- render --bundle "$source"
			return
			;;
		mockup:*)
			run "$folder" mockup-check -- mockup --check "$source"
			run "$folder" mockup-check-json -- mockup --check --json "$source"
			states="$(sed -n -e 's/^states: *\[\(.*\)\] *$/\1/p' "$source" | head -n 1)"
			i=0
			while IFS= read -r state; do
				state="$(sed -e 's/^ *//' -e 's/ *$//' <<< "$state")"
				[[ -z "$state" ]] && continue
				run "$folder" "render-state-$i" -- render "$source" --state "$state"
				i=$((i + 1))
			done < <(tr ',' '\n' <<< "$states")
			return
			;;
	esac
	run "$folder" render -- render "$source"
	run "$folder" render-attributes -- render "$source" --attributes -o render.svg
	run "$folder" parse -- parse "$source"
	run "$folder" format -- format "$source"
	run "$folder" format-file -- format "$source" -o format.mmd
	if [[ "$png" == true ]]; then
		run "$folder" render-png -- render "$source" -o render.png --font "$fonts/LiberationSans-Regular.ttf" --font "$fonts/LiberationSans-Bold.ttf"
	fi
}

# The cases run side by side, since each writes only to its own folder. Each processor has a worker, which takes the next
# case that no worker has, by making its folder in claims, until none is left. bash 3.2 has no wait -n for this.
worker() {
	local i
	for i in "${!names[@]}"; do
		mkdir "$out/claims/$i" 2> /dev/null || continue
		echo "${names[$i]}"
		if [[ "${names[$i]}" == cli ]]; then run_cli; else run_case "${names[$i]}"; fi
	done
}

workers=()
for ((i = 0; i < $(getconf _NPROCESSORS_ONLN 2> /dev/null || echo 4); i++)); do
	worker &
	workers+=($!)
done
stopped=false
for pid in "${workers[@]}"; do
	wait "$pid" || stopped=true
done
if [[ "$stopped" == true ]]; then
	echo "A worker stopped before its cases were done, so not every case was compared." >&2
	exit 1
fi

# Each line of the known differences is a case, a tab, its cause, a tab and its issue, such as #932.
known_cause() { awk -F'\t' -v name="$1" '!/^#/ && $1 == name { print $2 " (" $3 ")"; exit }' "$known"; }

same=()
differ=()
listed=()
unlisted=()
fixed=()
for name in "${names[@]}"; do
	folder="$(folder_of "$name")"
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
	for name in "${names[@]}"; do
		file="$(basename "$(folder_of "$name")")"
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
	echo "$(basename "${cli[0]}") over $(basename "${library[0]}") and $(basename "${icons[0]}"), against src/SplashTheMusical.Cli, on part $part of $parts of ${#all[@]} cases. The case \`cli\` is the checks of the command line."
	echo "Written by tools/packages/cli-compare.sh."
	echo
	echo "stdout, stderr, the exit code and the files written are the same in ${#same[@]} of ${#names[@]}, and differ in ${#differ[@]}."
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
	echo "$name differs between .NET's stm and the npm stm, and tools/packages/cli-compare-differences.txt does not list it. Its files are in ${out#"$repo"/}/cases/$(basename "$(folder_of "$name")")." >&2
	status=1
done
for name in ${fixed[@]+"${fixed[@]}"}; do
	echo "$name is the same in both commands, and tools/packages/cli-compare-differences.txt lists it. Remove its line." >&2
	status=1
done
exit $status
